using UnityEngine;


public class CreatureMovement : MonoBehaviour
{

    

    [SerializeField] float speed = 3f;

    Rigidbody2D rb;

    Vector2 moveDirection;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }
}
