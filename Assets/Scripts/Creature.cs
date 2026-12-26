using UnityEngine;

public class Creature : MonoBehaviour
{
    Health health;
    Knockback knockback;

    void Awake()
    {
        health = GetComponent<Health>();
        knockback = GetComponent<Knockback>();
    }

    public bool ReceiveHit(AbilityData ability, Creature attacker)
    {
        if (health.IsAlive)
        {
            health.TakeDamage(ability.Damage);
            Vector2 direction = transform.position - attacker.transform.position;
            knockback.Apply(direction, ability.KnockbackForce);
            return true;
        }
        return false;
    }
}
