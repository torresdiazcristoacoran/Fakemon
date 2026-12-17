using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] float damage = 10;

    public void Hit(Health targetHealth)
    {
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
            Debug.Log($"Hit {targetHealth.gameObject.name} for {damage} damage.");
        }
    }
}
