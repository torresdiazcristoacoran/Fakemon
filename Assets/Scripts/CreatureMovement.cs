using UnityEngine;


public class CreatureMovement : MonoBehaviour
{

    

    [SerializeField] float speed = 3f;

    Rigidbody2D rb;

    Vector2 moveDirection;
    float pauseTimer;

    float dashTimer;

    public bool IsDashing => dashTimer > 0f;

    [SerializeField] int maxDashCharges = 2;
    [SerializeField] float dashRechargeTime = 2f;     // seconds per charge
    [SerializeField] float moveDashDistance = 1.5f;
    [SerializeField] float moveDashDuration = 0.15f;

    int dashCharges;
    float rechargeTimer;

    // True while a knockback is pushing the creature.
    public bool IsPaused => pauseTimer > 0f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        dashCharges = maxDashCharges;
    }

    void FixedUpdate()
    {
        if (dashCharges < maxDashCharges)
        {
            rechargeTimer += Time.fixedDeltaTime;
            if (rechargeTimer >= dashRechargeTime)
            {
                dashCharges++;
                rechargeTimer = 0f;
            }
        }

        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.fixedDeltaTime;
            return;
        }

        if (IsDashing)
        {
            dashTimer -= Time.fixedDeltaTime;
            return;
        }

        rb.linearVelocity = moveDirection * speed;
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = Vector2.ClampMagnitude(direction, 1f);
    }

    public void Pause(float duration)
    {
        pauseTimer = duration;
        dashTimer = 0f;
    }

    public void Dash(Vector2 direction, float distance, float duration)
    {
        dashTimer = duration;                                  // how long it lasts
        rb.linearVelocity = direction.normalized * (distance/duration);   // speed
    }

    public bool TryDash(Vector2 direction)
    {
        if (dashCharges <= 0 || IsDashing || IsPaused || direction == Vector2.zero)
        {
            return false;
        }

        dashCharges--;
        Dash(direction , moveDashDistance, moveDashDuration);
        return true;
    }
}
