using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] float damage = 10;
    [SerializeField] float knockbackForce = 8f;
    [SerializeField] float hitDistance = 1f;
    [SerializeField] float hitRadius = 0.7f;
    [SerializeField] GameObject hitFlashPrefab;
    [SerializeField]float flashDuration = 0.15f;

    Vector2 aimDirection = Vector2.right;

    public void Hit(Health targetHealth)
    {
        Vector2 hitCenter = (Vector2)transform.position + aimDirection * hitDistance;

        GameObject flash = Instantiate(hitFlashPrefab, hitCenter, Quaternion.identity);
        Destroy(flash, flashDuration);

        Collider2D[] colliders = Physics2D.OverlapCircleAll(hitCenter, hitRadius);

        bool targetInside = false;
        foreach (Collider2D col in colliders)
        {
            if (col.GetComponent<Health>() == targetHealth)
            {
                targetInside = true;
                break;
            }
        }

        if (!targetInside)
        {
            Debug.Log("Miss");
            return;
        }

        targetHealth.TakeDamage(damage);
        Debug.Log($"Hit {targetHealth.gameObject.name} for {damage} damage.");

        Knockback knockback = targetHealth.GetComponent<Knockback>();
        if (knockback != null)
        {
            Vector2 direction = (targetHealth.transform.position - transform.position).normalized;
            knockback.Apply(direction, knockbackForce);
        }
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + (Vector3)aimDirection * hitDistance, hitRadius);
    }

    public void Aim(Vector2 direction)
    {
        aimDirection = direction.normalized;
    }
}
