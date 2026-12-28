using UnityEngine;

// Shows the creature on screen. It never decides anything about the fight.
public class CreatureVisuals : MonoBehaviour
{
    [SerializeField] float flipMargin = 0.3f;

    [Header("Animations")]
    [SerializeField] Sprite[] idleSprites;
    [SerializeField] Sprite[] flySprites;
    [SerializeField] Sprite[] hurtSprites;
    [SerializeField] float idleFps = 2f;
    [SerializeField] float flyFps = 9f;
    [SerializeField] float hurtFps = 10f;
    [SerializeField] float moveThreshold = 0.1f;

    SpriteRenderer spriteRenderer;
    CreatureAI creatureAI;
    Rigidbody2D body;
    CreatureMovement movement;

    float hurtTime;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        creatureAI = GetComponentInParent<CreatureAI>();
        body = GetComponentInParent<Rigidbody2D>();
        movement = GetComponentInParent<CreatureMovement>();
    }

    void Update()
    {
        if (creatureAI.Target != null)
        {
            FaceTarget();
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

        float currentSpeed = body.linearVelocity.magnitude;
        if (currentSpeed > moveThreshold)
        {
            PlayLoop(flySprites, flyFps);
        }
        else
        {
            PlayLoop(idleSprites, idleFps);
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
}
