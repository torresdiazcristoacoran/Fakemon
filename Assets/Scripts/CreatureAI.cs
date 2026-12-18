using UnityEngine;

public class CreatureAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float attackRange = 1.5f;
    [SerializeField] float anticipationTime = 0.5f;
    [SerializeField] float recoveryTime = 1f;
    [SerializeField] float rangedRange = 5f;
    [SerializeField] float rangedCooldown = 6f;
    [SerializeField] float meleeCooldown = 4f;
    [SerializeField] float distanceMargin = 0.5f;

    CreatureMovement movement;
    MeleeAttack meleeAttack;
    RangedAttack rangedAttack;
    Health targetHealth;
    float stateTimer;
    float rangedTimer;
    float meleeTimer;
    float desiredDistance;
    private bool useRanged;

    void Awake()
    {
        movement = GetComponent<CreatureMovement>();
        meleeAttack = GetComponent<MeleeAttack>();
        rangedAttack = GetComponent<RangedAttack>();
        if (target != null)
        {
            targetHealth = target.GetComponent<Health>();
        }
    }

    public enum CombatState
    {
        Approach, Anticipation, Strike, Recovery, Positioning
    }
    
    private CombatState state = CombatState.Approach;

    void Update()
    {
        if (!target.gameObject.activeInHierarchy)
        {
            movement.SetDirection(Vector2.zero);
            return;
        }

        rangedTimer -= Time.deltaTime;
        meleeTimer -= Time.deltaTime;

        float distance = Vector2.Distance(transform.position, target.position);

        switch (state)
        {
            case CombatState.Approach:
                movement.SetDirection(target.position - transform.position);
                if (distance <= attackRange && meleeTimer <= 0f)
                {
                    useRanged = false;
                    state = CombatState.Anticipation;
                    stateTimer = anticipationTime;
                    movement.SetDirection(Vector2.zero);
                    Debug.Log("Creature has entered attack range.");
                }
                else if (distance <= rangedRange && rangedTimer <= 0f)
                {
                    useRanged = true;
                    state = CombatState.Anticipation;
                    stateTimer = anticipationTime;
                    movement.SetDirection(Vector2.zero);
                    Debug.Log("Creature has entered ranged attack range.");
                }
                break;
            case CombatState.Anticipation:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    state = CombatState.Strike;
                    Debug.Log("Creature is striking.");
                }
                break;
            case CombatState.Strike:
                if (useRanged)
                {
                    rangedAttack.Fire(target);
                    rangedTimer = rangedCooldown;
                }
                else
                {
                    meleeAttack.Hit(targetHealth);
                    meleeTimer = meleeCooldown;
                }
                state = CombatState.Recovery;
                stateTimer = recoveryTime;
                break;
            case CombatState.Recovery:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    if (meleeTimer <= 0f || rangedTimer <= 0f)
                    {
                        state = CombatState.Approach;
                    }
                    else
                    {
                        state = CombatState.Positioning;
                    }
                }
                break;
            case CombatState.Positioning:
                float desiredDistance = attackRange;
                if (rangedTimer < meleeTimer)
                {
                    desiredDistance = rangedRange;
                }

                if (distance > desiredDistance)
                {
                    movement.SetDirection(target.position - transform.position);
                }
                else if (distance < desiredDistance - distanceMargin)
                {
                    movement.SetDirection(transform.position - target.position);
                }
                else
                {
                    movement.SetDirection(Vector2.zero);
                }

                if (meleeTimer <= 0f || rangedTimer <= 0f)
                {
                    state = CombatState.Approach;
                }
                break;
        }
    }
}
