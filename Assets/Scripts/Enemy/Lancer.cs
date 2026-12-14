using UnityEngine;

public class Lancer : MonoBehaviour
{
    enum LancerState
    {
        Idle,
        Interest,
        Attacking,
        Takeoff,
        Flying,
        Landing
    }

    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private EnemyDamageController damageController;
    [SerializeField] private Transform eye;
    [SerializeField] private Transform root;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float flightSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float interestDelay;
    [SerializeField] private float deaggroDelay;
    [SerializeField] private float attackRange;
    [SerializeField] private int thrustDamage;
    [SerializeField] private int chargeDamage;
    private float interestTimer = 0f;
    private Vector3 velocity = Vector3.zero;
    private float deaggroTimer = 0f;
    private GameObject player = null;
    private LancerState currentState = LancerState.Idle;
    private Vector3 playerHorizontal;
    private int layer;

    private void Awake()
    {
        layer = LayerMask.GetMask("Ground", "Player", "EnemyWall", "Enemy");
        damageController.OnDamageDealt += HandleHit;
    }

    private void FixedUpdate()
    {
        if (velocity.sqrMagnitude > 0.0001)
        {
            rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
        }
    }


    private void Update()
    {
        if (RespawnManager.Instance.IsPlayerDead || PauseController.Instance.isPaused)
        {
            return;
        }

        switch (currentState)
        {
            case LancerState.Idle:
                break;
            case LancerState.Interest:
                if (player == null)
                {
                    currentState = LancerState.Idle;
                    Debug.Log("Interest to idle because no player");
                    break;
                }

                playerHorizontal = new Vector3(player.transform.position.x, root.transform.position.y, player.transform.position.z);
                Rotate(playerHorizontal);

                if (deaggroTimer > 0f)
                {
                    deaggroTimer -= Time.deltaTime;

                    if (deaggroTimer <= 0f)
                    {
                        currentState = LancerState.Idle;
                        Debug.Log("Interest to idle because deaggro");
                    }
                }

                interestTimer -= Time.deltaTime;
                if (interestTimer < 0f)
                {
                    interestTimer = interestDelay;
                    if (CheckLineOfSight())
                    {
                        if (Vector3.Distance(playerHorizontal, root.position) < attackRange)
                        {
                            currentState = LancerState.Attacking;
                            Debug.Log("Interest to attack");
                            enemyAttack.Attack();
                            damageController.modifyDamage(thrustDamage);
                        }
                        else
                        {
                            currentState = LancerState.Takeoff;
                            Debug.Log("Interest to takeoff");
                            enemyAttack.Attack("Takeoff");
                            damageController.modifyDamage(chargeDamage);
                        }
                    }
                }
                break;
            case LancerState.Attacking:
                if (player == null)
                {
                    currentState = LancerState.Idle;
                    Debug.Log("Attack to idle because no player");
                    break;
                }

                if (enemyAttack.isAttacking)
                {
                    break;
                }

                playerHorizontal = new Vector3(player.transform.position.x, root.transform.position.y, player.transform.position.z);
                Rotate(playerHorizontal);

                float distance = Vector3.Distance(playerHorizontal, root.position);

                if (distance <= attackRange)
                {
                    enemyAttack.Attack();
                    damageController.modifyDamage(thrustDamage);
                }
                else if (distance > attackRange && CheckLineOfSight())
                {
                    currentState = LancerState.Takeoff;
                    Debug.Log("Attack to takeoff");
                    enemyAttack.Attack("Takeoff");
                    damageController.modifyDamage(chargeDamage);
                }
                else
                {
                    currentState = LancerState.Idle;
                    Debug.Log("Attack to idle because far away and no LOS");
                }
                break;
            case LancerState.Takeoff:
                if (player == null)
                {
                    currentState = LancerState.Idle;
                    Debug.Log("Takeoff to Idle because no player");
                    enemyAttack.Attack("Emergency");
                    break;
                }

                if (enemyAttack.isAttacking)
                {
                    playerHorizontal = new Vector3(player.transform.position.x, root.transform.position.y, player.transform.position.z);
                    Rotate(playerHorizontal);
                }
                else
                {
                    currentState = LancerState.Flying;
                    Debug.Log("Takeoff to flying");
                    velocity = eye.forward * flightSpeed;
                }
                break;
            case LancerState.Flying:
                if (player == null)
                {
                    Land();
                    Debug.Log("Flying to Landing because no player");
                    break;
                }

                if (Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, 7f, layer))
                {
                    Land();
                    Debug.Log("Flying to landing because raycast");
                }
                break;
            case LancerState.Landing:
                if (player == null)
                {
                    currentState = LancerState.Idle;
                    Debug.Log("Landing to idle because no player");
                    break;
                }

                if (!enemyAttack.isAttacking)
                {
                    currentState = LancerState.Interest;
                    Debug.Log("Landing to interest");
                }
                break;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (currentState == LancerState.Flying)
        {
            Land();
            Debug.Log("Flying to landing because collision");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") && currentState == LancerState.Idle)
        {
            Debug.Log("Idle to Interest");
            currentState = LancerState.Interest;
            player = other.attachedRigidbody.gameObject;
            deaggroTimer = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            if (deaggroTimer <= 0f)
            {
                deaggroTimer = deaggroDelay;
            }
        }
    }

    private bool CheckLineOfSight()
    {
        Vector3 direction = (player.transform.position - eye.transform.position).normalized;

        if (Physics.Raycast(eye.transform.position, direction, out RaycastHit hit, 100f, layer))
        {
            return hit.collider.gameObject.layer == LayerMask.NameToLayer("Player");
        }

        return false;
    }

    private void Rotate(Vector3 playerHorizontal)
    {
        Vector3 desiredDirection = (playerHorizontal - root.position).normalized;

        Vector3 newDirection = Vector3.RotateTowards(root.forward,
                                                     desiredDirection,
                                                     turnSpeed * Time.deltaTime,
                                                     0f);
        newDirection.Normalize();

        root.rotation = Quaternion.LookRotation(newDirection);
    }

    private void HandleHit()
    {
        if (currentState == LancerState.Flying)
        {
            Land();
            Debug.Log("Flying to landing because damage");
        }
    }

    private void Land()
    {
        currentState = LancerState.Landing;
        enemyAttack.Attack("Land");
        velocity = Vector3.zero;
    }
}
