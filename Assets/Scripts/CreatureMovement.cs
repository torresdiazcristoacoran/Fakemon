using UnityEngine;


public class CreatureMovement : MonoBehaviour
{

    

    [SerializeField] float speed = 3f;

    Rigidbody2D rb;

    Vector2 moveDirection;
    float pauseTimer;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.fixedDeltaTime;
            return;
        }
        rb.linearVelocity = moveDirection * speed;
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    public void Pause(float duration)
    {
        pauseTimer = duration;
    }
}
