using UnityEngine;

public class CreatureAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float recoveryTime = 1f;
    [SerializeField] float distanceMargin = 0.5f;
    [SerializeField] float minSideTime = 0.8f;
    [SerializeField] float maxSideTime = 2f;
    [SerializeField] float approachCurve = 0.5f;
    [SerializeField] float straightChance = 0.3f;
    [SerializeField] LayerMask wallMask;
    [SerializeField] float wallCheckDistance = 1f;
    [SerializeField] float cooldownJitter = 1f;
    [SerializeField] AbilityData[] abilities;
    [SerializeField] float retreatChance = 0.1f;

    public enum CombatState
    {
        Approach, Anticipation, Strike, Recovery, Positioning, KO, Idle
    }

    public Transform Target => target;

    CombatState state = CombatState.Approach;

    CreatureMovement movement;
    AbilityRunner abilityRunner;
    Health health;
    Health targetHealth;
    AbilitySlot[] slots;
    AbilitySlot currentSlot;

    float stateTimer;
    float sideTimer;
    float wallLockTimer;
    int sideSign = 1;
    float currentCurve;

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
        slots = new AbilitySlot[abilities.Length];
        
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new AbilitySlot(abilities[i]);
        }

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

        Vector2 safeDirection = AvoidWalls(moveDirection);   // never dash into a wall
        movement.SetDirection(safeDirection);

        // Automatic dashes only forward or sideways; hopping back is left to chance.
        bool isMovingAway = Vector2.Angle(safeDirection, toTarget) > 100f;

        if ((state == CombatState.Approach || state == CombatState.Positioning) && !isMovingAway)
        {
            movement.TryDash(safeDirection);
        }
    }

    // ---------- States ----------

    void UpdateApproach()
    {
        currentSlot = ChooseSlot();

        if (currentSlot != null)
        {
            abilityRunner.Aim(currentSlot.Data, target.position - transform.position);
            EnterState(CombatState.Anticipation, currentSlot.Data.AnticipationTime);
            return;
        }

        moveDirection = toTarget + sideways * currentCurve;
    }

    void UpdateAnticipation()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            // Start the cooldown of the ability slot with a random jitter to avoid predictable patterns.
            abilityRunner.Execute();
            EnterState(CombatState.Strike);
        }
    }

    void UpdateStrike()
    {
        if (!abilityRunner.IsRunning)
        {
            currentSlot.StartCooldown(1f, Random.Range(0, cooldownJitter));

            EnterState(CombatState.Recovery, recoveryTime);
        }
        
       
    }

    void UpdateRecovery()
    {
        stateTimer -= Time.deltaTime;
        moveDirection = -toTarget;
        if (stateTimer <= 0f)
        {
            // Sometimes hop away after attacking.
            if (Random.value < retreatChance)
            {
                movement.TryDash(AvoidWalls(-toTarget));
            }
            EnterState(HasReadyAttack() ? CombatState.Approach : CombatState.Positioning);
        }
    }

    void UpdatePositioning()
    {
        float desiredDistance = NextReadySlot().Data.Range;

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

    AbilitySlot NextReadySlot()
    {
        AbilitySlot best = slots[0];

        foreach (var slot in slots)
        {
            if (slot.Remaining < best.Remaining)
            {
                best = slot;
            }   
        }

        return best;
    }


    AbilitySlot ChooseSlot()
    {
        foreach (var slot in slots)
        {
            if (slot.IsReady && distance <= slot.Data.Range)
            {
                return slot;
            }
        }
        return null;
    }

    bool HasReadyAttack()
    {
        foreach (var slot in slots)
        {
            if (slot.IsReady)
            {
                return true;
            }
        }

        return false;
    }

    void TickCooldowns()
    {
        wallLockTimer -= Time.deltaTime;
        sideTimer -= Time.deltaTime;

        foreach (var slot in slots)
        {
            slot.Tick(Time.deltaTime);
        }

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
        abilityRunner.Cancel();
        movement.SetDirection(Vector2.zero);
    }

    void HandleTargetDied()
    {
        state = CombatState.Idle;
        movement.SetDirection(Vector2.zero);
    }
}
