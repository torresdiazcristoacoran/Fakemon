using UnityEngine;

public class CreatureAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float attackRange = 1.5f;

    CreatureMovement movement;

    void Awake()
    {
        movement = GetComponent<CreatureMovement>();
    }

    public enum CombatState
    {
        Approach, Attack
    }
    
    private CombatState state = CombatState.Approach;

    void Update()
    {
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
                break;
        }
    }
}
