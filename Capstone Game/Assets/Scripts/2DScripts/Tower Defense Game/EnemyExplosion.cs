
using UnityEngine;

public class EnemyExplosion : MonoBehaviour
{
    public float explosionRadius = 1.5f;
    public float towerDamage = 100f;

    public void Explode()
    {
        Collider2D[] objects = Physics2D.OverlapCircleAll(
            transform.position,
            explosionRadius
        );

        foreach (Collider2D hit in objects)
        {
            TowerHealth tower =
                hit.GetComponentInParent<TowerHealth>();

            if (tower != null)
            {
                tower.TakeDamage(towerDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
