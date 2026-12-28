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
    [SerializeField] AbilityData[] abilities;

    public enum CombatState
    {
        Approach, Anticipation, Strike, Recovery, Positioning, KO, Idle
    }

    public Transform Target => target;

    CombatState state = CombatState.Approach;

    CreatureMovement movement;
    AbilityRunner abilityRunner;
    RangedAttack rangedAttack;
    Health health;
    Health targetHealth;

    float stateTimer;
    float rangedTimer;
    float meleeTimer;
    float sideTimer;
    float wallLockTimer;
    int sideSign = 1;
    float currentCurve;
    bool useRanged;

    // Calculated once per frame in Update and read by the state methods.
    float distance;
    Vector2 toTarget;
    Vector2 sideways;
    Vector2 moveDirection;

    void Awake()
    {
        movement = GetComponent<CreatureMovement>();
        health = GetComponent<Health>();
        abilityRunner = GetComponent<AbilityRunner>();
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

    void Update()
    {
        if (!CanAct())
        {
            movement.SetDirection(Vector2.zero);
            return;
        }

        TickCooldowns();
        distance = Vector2.Distance(transform.position, target.position);
        UpdateSide();
        moveDirection = Vector2.zero;

        switch (state)
        {
            case CombatState.Approach: UpdateApproach(); break;
            case CombatState.Anticipation: UpdateAnticipation(); break;
            case CombatState.Strike: UpdateStrike(); break;
            case CombatState.Recovery: UpdateRecovery(); break;
            case CombatState.Positioning: UpdatePositioning(); break;
        }

        movement.SetDirection(AvoidWalls(moveDirection));
    }

    // ---------- States ----------

    void UpdateApproach()
    {
        if (distance <= attackRange && meleeTimer <= 0f)
        {
            useRanged = false;
            abilityRunner.Aim(abilities[0], toTarget);
            EnterState(CombatState.Anticipation, anticipationTime);
            return;
        }

        if (distance <= rangedRange && rangedTimer <= 0f)
        {
            useRanged = true;
            EnterState(CombatState.Anticipation, anticipationTime);
            return;
        }

        moveDirection = toTarget + sideways * currentCurve;
    }

    void UpdateAnticipation()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            EnterState(CombatState.Strike);
        }
    }

    void UpdateStrike()
    {
        if (useRanged)
        {
            rangedAttack.Fire(target);
            rangedTimer = rangedCooldown + Random.Range(0f, cooldownJitter);
        }
        else
        {
            abilityRunner.Execute();
            meleeTimer = meleeCooldown + Random.Range(0f, cooldownJitter);
        }
        EnterState(CombatState.Recovery, recoveryTime);
    }

    void UpdateRecovery()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            EnterState(HasReadyAttack() ? CombatState.Approach : CombatState.Positioning);
        }
    }

    void UpdatePositioning()
    {
        float desiredDistance = rangedTimer < meleeTimer ? rangedRange : attackRange;

        if (distance > desiredDistance)
        {
            moveDirection = toTarget;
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

        if (HasReadyAttack())
        {
            EnterState(CombatState.Approach);
        }
    }

    // ---------- Helpers ----------

    // The only place where the state changes.
    void EnterState(CombatState newState, float duration = 0f)
    {
        state = newState;
        stateTimer = duration;
        Debug.Log($"{name} enters {newState}");
    }

    bool CanAct()
    {
        return state != CombatState.KO && state != CombatState.Idle && target != null;
    }

    bool HasReadyAttack()
    {
        return meleeTimer <= 0f || rangedTimer <= 0f;
    }

    void TickCooldowns()
    {
        rangedTimer -= Time.deltaTime;
        meleeTimer -= Time.deltaTime;
        wallLockTimer -= Time.deltaTime;
        sideTimer -= Time.deltaTime;
    }

    // Picks the side to circle around the target: random every few seconds,
    // stays on its own side of the target and turns away from walls.
    void UpdateSide()
    {
        if (sideTimer <= 0f)
        {
            sideSign = Random.value < 0.5f ? 1 : -1;
            currentCurve = Random.value < straightChance ? 0f : approachCurve;
            sideTimer = Random.Range(minSideTime, maxSideTime);
        }

        toTarget = target.position - transform.position;
        sideways = new Vector2(-toTarget.y, toTarget.x) * sideSign;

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
    }

    bool IsWallAhead(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, wallCheckDistance, wallMask);
        Color rayColor = hit.collider != null ? Color.red : Color.green;
        Debug.DrawRay(transform.position, direction.normalized * wallCheckDistance, rayColor);
        return hit.collider != null;
    }

    // Removes the horizontal or vertical part of the direction that goes into a wall.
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

    // ---------- Events ----------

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
}
