using System.Collections;
using UnityEngine;

public class AbilityRunner : MonoBehaviour
{
    [SerializeField] float flashDuration = 0.15f;

    Creature owner;
    CreatureMovement movement;
    AbilityData ability;
    Vector2 aimDirection;

    void Awake()
    {
        owner = GetComponent<Creature>();
        movement = GetComponent<CreatureMovement>();
    }

    public bool IsRunning { get; private set; }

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

        if (!IsRunning)
        {
            StartCoroutine(Run());
        }
    }

    public void Cancel()
    {
        StopAllCoroutines();
        IsRunning = false;
    }

    IEnumerator Run()
    {
        IsRunning = true;

        if (ability.DashDistance > 0f)
        {
            movement.Dash(aimDirection, ability.DashDistance, ability.DashDuration);                        // direction, distance, duration
            yield return new WaitForSeconds(ability.DashDuration);      // wait until the dash ends
        }

        if (!TryHit())
        {
            Debug.Log("Missed all targets.");
        }

        IsRunning = false;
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
