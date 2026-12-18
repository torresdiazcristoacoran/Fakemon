using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 10;
    [SerializeField] float damage = 10f;

    [SerializeField] float knockbackForce = 8f;
    [SerializeField] float maxDistance = 5f;

    Rigidbody2D rb;
    Vector2 startPosition;

    void Awake()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Vector2.Distance(startPosition, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.gameObject.GetComponent<Health>();
        Knockback knockback = collision.gameObject.GetComponent<Knockback>();

        if (knockback != null)
        {
            knockback.Apply(rb.linearVelocity, knockbackForce);
        }

        if (health != null)
        {
            health.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
