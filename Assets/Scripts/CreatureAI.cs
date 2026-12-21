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
    [SerializeField] float minSideTime = 0.8f;
    [SerializeField] float maxSideTime = 2f;
    [SerializeField] float approachCurve = 0.5f;
    [SerializeField] float straightChance = 0.3f;
    [SerializeField] LayerMask wallMask;
    [SerializeField] float wallCheckDistance = 1f;
    [SerializeField] float cooldownJitter = 1f;

    CreatureMovement movement;
    MeleeAttack meleeAttack;
    RangedAttack rangedAttack;
    Health targetHealth;
    private Health health;
    float stateTimer;
    float rangedTimer;
    float meleeTimer;
    float sideTimer;
    float wallLockTimer;
    int sideSign = 1;
    float currentCurve;
    private bool useRanged;

    void Awake()
    {
        movement = GetComponent<CreatureMovement>();
        health = GetComponent<Health>();
        meleeAttack = GetComponent<MeleeAttack>();
        rangedAttack = GetComponent<RangedAttack>();
        if (target != null)
        {
            targetHealth = target.GetComponent<Health>();
        }
    }

    void OnEnable()
    {
        health.OnDied += HandleDied;
        if (targetHealth != null)
        {
            targetHealth.OnDied += HandleTargetDied;
        }
    }

    void OnDisable()
    {
        health.OnDied -= HandleDied;
        if (targetHealth != null)
        {
            targetHealth.OnDied -= HandleTargetDied;
        }
    }

    bool IsWallAhead(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, wallCheckDistance, wallMask);
        Color rayColor = hit.collider != null ? Color.red : Color.green;
        Debug.DrawRay(transform.position, direction.normalized * wallCheckDistance, rayColor);
        return hit.collider != null;
    }

    Vector2 AvoidWalls(Vector2 direction)
    {
        direction.Normalize();

        if (IsWallAhead(new Vector2(direction.x, 0f)))
        {
            direction.x = 0f;
        }

        if (IsWallAhead(new Vector2(0f, direction.y)))
        {
            direction.y = 0f;
        }

        return direction;
    }

    void HandleDied()
    {
        state = CombatState.KO;
        movement.SetDirection(Vector2.zero);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.gray;
        }
    }

    void HandleTargetDied()
    {
        state = CombatState.Idle;
        movement.SetDirection(Vector2.zero);
    }

    public enum CombatState
    {
        Approach, Anticipation, Strike, Recovery, Positioning, KO, Idle
    }
    
    private CombatState state = CombatState.Approach;

    void Update()
    {
        if (state == CombatState.KO || state == CombatState.Idle)
        {
            movement.SetDirection(Vector2.zero);
            return;
        }

        if (target == null)
        {
            movement.SetDirection(Vector2.zero);
            return;
        }

        rangedTimer -= Time.deltaTime;
        meleeTimer -= Time.deltaTime;

        wallLockTimer -= Time.deltaTime;

        float distance = Vector2.Distance(transform.position, target.position);

        sideTimer -= Time.deltaTime;
        if (sideTimer <= 0f)
        {
            sideSign = Random.value < 0.5f ? 1 : -1;
            currentCurve = Random.value < straightChance ? 0f : approachCurve;
            sideTimer = Random.Range(minSideTime, maxSideTime);
        }
        Vector2 toTarget = target.position - transform.position;
        Vector2 sideways = new Vector2(-toTarget.y, toTarget.x) * sideSign;

        if (wallLockTimer <= 0f && Mathf.Abs(toTarget.y) > Mathf.Abs(toTarget.x) && !IsWallAhead(-toTarget))
        {
            sideSign = (int)(Mathf.Sign(toTarget.x) * Mathf.Sign(toTarget.y));
            sideways = new Vector2(-toTarget.y, toTarget.x) * sideSign;
        }

        if (IsWallAhead(sideways))
        {
            sideSign = -sideSign;
            sideways = -sideways;
            wallLockTimer = minSideTime;
        }

        Vector2 moveDirection = Vector2.zero;

        switch (state)
        {
            case CombatState.Approach:
                moveDirection = toTarget + sideways * currentCurve;
                if (distance <= attackRange && meleeTimer <= 0f)
                {
                    useRanged = false;
                    state = CombatState.Anticipation;
                    stateTimer = anticipationTime;
                    moveDirection = Vector2.zero;
                    Debug.Log("Creature has entered attack range.");
                }
                else if (distance <= rangedRange && rangedTimer <= 0f)
                {
                    useRanged = true;
                    state = CombatState.Anticipation;
                    stateTimer = anticipationTime;
                    moveDirection = Vector2.zero;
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
                    rangedTimer = rangedCooldown + Random.Range(0f, cooldownJitter);
                }
                else
                {
                    meleeAttack.Hit(targetHealth);
                    meleeTimer = meleeCooldown + Random.Range(0f, cooldownJitter);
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
                    moveDirection = target.position - transform.position;
                }
                else if (distance < desiredDistance - distanceMargin)
                {
                    if (wallLockTimer > 0f || IsWallAhead(-toTarget))
                    {
                        moveDirection = sideways;
                        wallLockTimer = minSideTime;
                    }
                    else
                    {
                        moveDirection = -toTarget;
                    }
                }
                else
                {
                    moveDirection = sideways;
                }

                if (meleeTimer <= 0f || rangedTimer <= 0f)
                {
                    state = CombatState.Approach;
                }
                break;
        }
        movement.SetDirection(AvoidWalls(moveDirection));
    }
}
