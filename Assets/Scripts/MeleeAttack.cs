using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] float damage = 10;
    [SerializeField] float knockbackForce = 8f;

    public void Hit(Health targetHealth)
    {
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
            Debug.Log($"Hit {targetHealth.gameObject.name} for {damage} damage.");
            Knockback knockback = targetHealth.gameObject.GetComponent<Knockback>();
            if (knockback != null)
            {
                Vector2 direction = (targetHealth.transform.position - transform.position).normalized;
                knockback.Apply(direction, knockbackForce);
            }
        }
    }
}
