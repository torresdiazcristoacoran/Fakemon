using UnityEngine;


public class CreatureMovement : MonoBehaviour
{

    [SerializeField] Transform target;

    [SerializeField] float speed = 3f;

    Rigidbody2D rb;

    private bool isMoving = true;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isMoving || target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    public void SetMoving(bool value)
    {
        isMoving = value;
    }
}
