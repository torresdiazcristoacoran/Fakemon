using UnityEngine;

public class RangedAttack : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Projectile projectilePrefab;
    [SerializeField] float fireInterval = 2f;
    float fireTimer;

    void Awake()
    {
        fireTimer = fireInterval;
    }

    void Update()
    {
        if (target != null && target.gameObject.activeInHierarchy)
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f)
            {
                Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                Physics2D.IgnoreCollision(projectile.GetComponent<Collider2D>(), GetComponent<Collider2D>());
                projectile.Launch((target.position - transform.position).normalized);
                fireTimer = fireInterval;
            }
        }
    }
}
