using UnityEngine;

public class CreatureAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float attackRange = 1.5f;
    [SerializeField] float attackInterval = 1f;

    CreatureMovement movement;
    MeleeAttack meleeAttack;
    Health targetHealth;
    float attackTimer;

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
        Approach, Attack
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
                    state = CombatState.Attack;
                    movement.SetMoving(false);
                    Debug.Log("Creature has entered attack range.");
                }
                break;
            case CombatState.Attack:
                if (Vector2.Distance(transform.position, target.position) > attackRange)
                {
                    state = CombatState.Approach;
                    movement.SetMoving(true);
                    Debug.Log("Creature has left attack range.");
                }
                else 
                {
                    attackTimer -= Time.deltaTime;
                    if (attackTimer <= 0f)
                    {
                        meleeAttack.Hit(targetHealth);
                        attackTimer = attackInterval;
                    }
                }
                    break;
        }
    }
}
