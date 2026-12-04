using UnityEngine;
using System.Collections;

public class BombExplosion : MonoBehaviour
{
    [Header("Explosion Settings")]
    public GameObject explosionPrefab;
    public float explosionRadius = 5f;
    public float explosionForce = 500f;
    public int damage = 25;

    [Header("Timer Settings")]
    public float explosionDelay = 3f;

    private bool hasExploded = false;
    private bool countdownStarted = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (hasExploded || countdownStarted)
            return;
        
        countdownStarted = true;
        StartCoroutine(ExplosionCountdown());
    }
    
    private IEnumerator ExplosionCountdown()
    {
        yield return new WaitForSeconds(explosionDelay);

        Explode();
    }

    private void Explode()
    {
        hasExploded = true;

        // Create the explosion visual effect
        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );

            
        }

        // Find objects within explosion radius
        Collider[] objects = Physics.OverlapSphere(
            transform.position,
            explosionRadius
        );

        foreach (Collider obj in objects)
        {
            // Apply damage to the player
            //PlayerHealth player = obj.GetComponent<PlayerHealth>();

            //if (player != null)
            //{
            //    player.TakeDamage(damage);
            //}
            // damage platform
            PlatformHealth platform = obj.GetComponentInParent<PlatformHealth>();
            if (platform != null)
            {
            platform.TakeDamage(damage);
            }


            // Apply physics force to objects with rigidbodies
            Rigidbody rb = obj.GetComponent<Rigidbody>();


            if (rb != null)
            {
                rb.AddExplosionForce(
                    explosionForce,
                    transform.position,
                    explosionRadius
                );
            }
        }

        // Remove the bomb
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
