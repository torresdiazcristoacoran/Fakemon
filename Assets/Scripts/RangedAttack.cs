using UnityEngine;

public class RangedAttack : MonoBehaviour
{
    [SerializeField] Projectile projectilePrefab;

    public void Fire(Transform target)
    {
        if (projectilePrefab != null && target != null)
        {
            Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            Physics2D.IgnoreCollision(projectile.GetComponent<Collider2D>(), GetComponent<Collider2D>());
            projectile.Launch((target.position - transform.position).normalized);
        }
    }
}
