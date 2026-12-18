using UnityEngine;

public class Knockback : MonoBehaviour
{
    Rigidbody2D rb;

    [SerializeField] float pauseDuration = 0.3f;
    CreatureMovement movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<CreatureMovement>();
    }

    
    public void Apply(Vector2 direction, float force)
    {
        rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
        if (movement != null)
        {
            movement.Pause(pauseDuration);
        }
    }
}
