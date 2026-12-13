using UnityEngine;
using UnityEngine.SceneManagement;

public class MagicMissileController : MonoBehaviour
{
    private GameObject enemy = null;
    private Rigidbody rb;
    private bool hit = false;
    private float initialSpeed;

    [SerializeField] private float turnRate;
    [SerializeField] private float minSpeedPercentage;
    [SerializeField] private int damage;
    [SerializeField] private ParticleSystem trail;
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private bool enemyVariant = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (enemy)
        {
            Vector3 desiredDirection = (enemy.transform.position - transform.position).normalized;

            float angle = Vector3.Angle(rb.linearVelocity, desiredDirection);
            float turnMultiplier = Mathf.Max(1f, Mathf.Pow(angle / 45f, 3));

            Vector3 newDirection = Vector3.RotateTowards(rb.linearVelocity.normalized,
                                                         desiredDirection,
                                                         turnRate * Time.fixedDeltaTime * turnMultiplier,
                                                         0f);
            newDirection.Normalize();
            rb.linearVelocity = newDirection * rb.linearVelocity.magnitude;
            rb.rotation = Quaternion.LookRotation(newDirection);


            rb.linearVelocity = rb.linearVelocity.normalized * initialSpeed;
            float velocityFactor = Mathf.Pow(1f - (angle / 180f), 3);
            rb.linearVelocity *= Mathf.Max(minSpeedPercentage, velocityFactor);

        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hit)
        {
            return;
        }

        if (enemyVariant)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                PlayerStats.Instance.DecreaseHealth(damage);
                hit = true;
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();

            if (enemyHealth)
            {
                enemyHealth.DecreaseHealth(damage);
                hit = true;
            }

        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            hit = true;
            EnemyHealth enemyHealth = collision.gameObject.GetComponentInParent<EnemyHealth>();

            if (enemyHealth)
            {
                enemyHealth.DecreaseHealth(damage);
            }
        }

        trail.transform.parent = null;
        trail.Stop();
        Destroy(trail.gameObject, trail.main.startLifetime.constantMax);
        Destroy(gameObject);
        GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        SceneManager.MoveGameObjectToScene(effect, gameObject.scene);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (enemyVariant && other.gameObject.layer != LayerMask.NameToLayer("PlayerHoming"))
        {
            return;
        }

        if (!enemyVariant && other.gameObject.layer != LayerMask.NameToLayer("EnemyHoming"))
        {
            return;
        }

        if (!enemy)
        {
            Vector3 direction = (other.gameObject.transform.position - transform.position).normalized;

            if (Vector3.Angle(direction, rb.linearVelocity) > 45f)
            {
                return;
            }

            enemy = other.gameObject;
            initialSpeed = rb.linearVelocity.magnitude;

            DestroyAfterTime destroyAfterTime = GetComponent<DestroyAfterTime>();
            if (destroyAfterTime)
            {
                if (!enemyVariant)
                {
                    destroyAfterTime.AddTime(3f);
                }
            }
        }
    }
}
