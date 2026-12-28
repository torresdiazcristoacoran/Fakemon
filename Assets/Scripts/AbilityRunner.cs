using UnityEngine;

public class AbilityRunner : MonoBehaviour
{
    [SerializeField] float flashDuration = 0.15f;

    Creature owner;
    AbilityData ability;
    Vector2 aimDirection;

    void Awake()
    {
        owner = GetComponent<Creature>();
    }

    public void Aim(AbilityData ability, Vector2 aimDirection)
    {
        this.ability = ability;
        this.aimDirection = aimDirection.normalized;
    }

    public void Execute()
    {
        if (ability == null)
        {
            Debug.LogWarning("Ability not set. Call Aim() before Execute().");
            return;
        }

        bool hitSuccessful = TryHit();

        if (!hitSuccessful)
        {
            Debug.Log("Missed all targets.");
        }
    }

    bool TryHit()
    {
        Vector2 hitCenter = (Vector2)owner.transform.position + aimDirection * ability.HitDistance;

        GameObject flash = Instantiate(ability.HitEffectPrefab, hitCenter, Quaternion.identity);
        Destroy(flash, flashDuration);

        Collider2D[] colliders = Physics2D.OverlapCircleAll(hitCenter, ability.HitRadius);
        
        foreach (Collider2D col in colliders)
        {
            Creature target = col.GetComponent<Creature>();
            if (target != null && target != owner)
            {
                bool hitSuccessful = target.ReceiveHit(ability, owner);
                if (hitSuccessful)
                {
                    Debug.Log($"Hit {target.gameObject.name} for {ability.Damage} damage.");
                    return true;
                }
            }
        }
        return false;
    }

    // Shows the hit area in the Scene view while the creature is selected.
    void OnDrawGizmosSelected()
    {
        if (ability == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + aimDirection * ability.HitDistance, ability.HitRadius);
    }
}
