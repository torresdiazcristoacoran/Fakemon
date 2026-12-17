using UnityEngine;

public class CreatureAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float attackRange = 1.5f;
    [SerializeField] float anticipationTime = 0.5f;
    [SerializeField] float recoveryTime = 1f;

    CreatureMovement movement;
    MeleeAttack meleeAttack;
    Health targetHealth;
    float stateTimer;

    void Awake()
    {
        movement = GetComponent<CreatureMovement>();
        meleeAttack = GetComponent<MeleeAttack>();
        if (target != null)
        {
            targetHealth = target.GetComponent<Health>();
        }
    }

    public enum CombatState
    {
        Approach, Anticipation, Strike, Recovery
    }
    
    private CombatState state = CombatState.Approach;

    void Update()
    {
        if (!target.gameObject.activeInHierarchy)
        {
            movement.SetMoving(false);
            return;
        }


        switch (state)
        {
            case CombatState.Approach:
                if (Vector2.Distance(transform.position, target.position) <= attackRange)
                {
                    state = CombatState.Anticipation;
                    stateTimer = anticipationTime;
                    movement.SetMoving(false);
                    Debug.Log("Creature has entered attack range.");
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
                meleeAttack.Hit(targetHealth);
                state = CombatState.Recovery;
                stateTimer = recoveryTime;
                break;
            case CombatState.Recovery:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    state = CombatState.Approach;
                    movement.SetMoving(true);
                    Debug.Log("Creature has recovered and is approaching again.");
                }
                break;
        }
    }
}
