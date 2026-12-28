using UnityEngine;

// Shows the creature on screen. It never decides anything about the fight.
public class CreatureVisuals : MonoBehaviour
{
    // The sprites of one view of the creature.
    [System.Serializable]
    class ViewSprites
    {
        public Sprite[] idle;
        public Sprite[] fly;
    }

    [SerializeField] float flipMargin = 0.3f;

    [Header("Views")]
    [SerializeField] float verticalAngle = 40f;
    [SerializeField] float angleMargin = 5f;
    [SerializeField] ViewSprites side;
    [SerializeField] ViewSprites up;
    [SerializeField] ViewSprites down;

    [Header("Animations")]
    [SerializeField] Sprite[] hurtSprites;
    [SerializeField] float idleFps = 2f;
    [SerializeField] float flyFps = 9f;
    [SerializeField] float hurtFps = 10f;
    [SerializeField] float moveThreshold = 0.1f;

    SpriteRenderer spriteRenderer;
    CreatureAI creatureAI;
    Rigidbody2D body;
    CreatureMovement movement;
    Health health;

    ViewSprites currentView;
    float hurtTime;
    bool isDead;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        creatureAI = GetComponentInParent<CreatureAI>();
        body = GetComponentInParent<Rigidbody2D>();
        movement = GetComponentInParent<CreatureMovement>();
        health = GetComponentInParent<Health>();
        currentView = side;
    }

    void OnEnable()
    {
        health.OnDied += HandleDied;
    }

    void OnDisable()
    {
        health.OnDied -= HandleDied;
    }

    void Update()
    {
        if (creatureAI.Target != null)
        {
            FaceTarget();
            UpdateView();
        }

        UpdateAnimation();
    }

    // The sprite is drawn facing left, so flipX makes it face right.
    void FaceTarget()
    {
        float offsetX = creatureAI.Target.position.x - transform.position.x;
        if (offsetX > flipMargin)
        {
            spriteRenderer.flipX = true;
        }
        else if (offsetX < -flipMargin)
        {
            spriteRenderer.flipX = false;
        }
    }

    // Looks up or down when the target is steep enough, and sideways otherwise.
    void UpdateView()
    {
        Vector2 toTarget = creatureAI.Target.position - creatureAI.transform.position;

        // 0 degrees: the target is at one side. 90 degrees: it is right above or below.
        float angle = Mathf.Atan2(Mathf.Abs(toTarget.y), Mathf.Abs(toTarget.x)) * Mathf.Rad2Deg;

        // The margin makes it harder to leave the current view, so it does not flicker.
        float limit = currentView == side ? verticalAngle + angleMargin : verticalAngle - angleMargin;

        if (angle < limit)
        {
            currentView = side;
        }
        else
        {
            currentView = toTarget.y > 0f ? up : down;
        }
    }

    // Being pushed goes first; otherwise it flies while moving and breathes while still.
    void UpdateAnimation()
    {
        if (movement.IsPaused)
        {
            PlayOnce(hurtSprites, hurtFps, hurtTime);
            hurtTime += Time.deltaTime;
            return;
        }

        hurtTime = 0f;

        if (isDead)
        {
            return;
        }

        float currentSpeed = body.linearVelocity.magnitude;
        if (currentSpeed > moveThreshold)
        {
            PlayLoop(currentView.fly, flyFps);
        }
        else
        {
            PlayLoop(currentView.idle, idleFps);
        }
    }

    // Shows the frame that corresponds to this moment and loops forever.
    void PlayLoop(Sprite[] sprites, float fps)
    {
        // Creatures without animation keep their single sprite.
        if (sprites.Length == 0)
        {
            return;
        }

        int frameIndex = (int)(Time.time * fps) % sprites.Length;

        spriteRenderer.sprite = sprites[frameIndex];
    }

    // Plays from the first frame and stays on the last one.
    void PlayOnce(Sprite[] sprites, float fps, float elapsedTime)
    {
        if (sprites.Length == 0)
        {
            return;
        }

        int frameIndex = Mathf.Min((int)(elapsedTime * fps), sprites.Length - 1);

        spriteRenderer.sprite = sprites[frameIndex];
    }

    void HandleDied()
    {
        isDead = true;
        spriteRenderer.color = Color.gray;
    }
}
