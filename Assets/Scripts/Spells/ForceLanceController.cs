using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ForceLanceController : MonoBehaviour
{
    [SerializeField] private int damage = 15;
    [SerializeField] private GameObject impactEffectPrefab;
    HashSet<Rigidbody> hitEnemies = new HashSet<Rigidbody>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (other.attachedRigidbody == null)
            {
                return;
            }

            if (hitEnemies.Contains(other.attachedRigidbody))
            {
                Debug.Log("Already hit: " + other.attachedRigidbody.name);
                return;
            }

            hitEnemies.Add(other.attachedRigidbody);

            EnemyHealth enemyHealth = other.attachedRigidbody.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.DecreaseHealth(damage);
            }
            else
            {
                Debug.LogWarning("No Enemy Health found on " + other.attachedRigidbody.name);
            }

            GameObject effect = Instantiate(impactEffectPrefab, transform.position, Quaternion.LookRotation(transform.forward) * Quaternion.Euler(90, 0, 0));
            SceneManager.MoveGameObjectToScene(effect, gameObject.scene);
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            GameObject effect = Instantiate(impactEffectPrefab, transform.position, Quaternion.LookRotation(transform.forward) * Quaternion.Euler(90, 0, 0));
            SceneManager.MoveGameObjectToScene(effect, gameObject.scene);

        }
    }
}
