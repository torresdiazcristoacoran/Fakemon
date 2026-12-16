using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] float damage = 10;

    void OnCollisionEnter2D(Collision2D collision)
    {
        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}
