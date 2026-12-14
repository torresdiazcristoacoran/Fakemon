using UnityEngine;


public class CreatureMovement : MonoBehaviour
{

    [SerializeField] Transform target;

    [SerializeField] float speed = 3f;

    Rigidbody2D rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
}
