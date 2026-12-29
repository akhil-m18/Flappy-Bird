
using UnityEngine;
using System.Collections;

public class Bird : MonoBehaviour
{
    [Header("Movement")]
    public float jumpForce = 5f;
    public float minY = -6f;
    public float maxY = 6f;

    [Header("Death Animation")]
    public float deathDuration = 1f;
    public float spinSpeed = 540f;

    Rigidbody2D rb;

    Animator birdAnimator;
    BirdRotation birdRotation;
    BirdHitShake hitShake;
    BirdHitFlash hitFlash;
    CameraShake cameraShake;

    Transform birdVisual;

    bool isDead = false;
    float originalGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Stop bird before game starts
        originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        birdVisual = transform.Find("BirdVisual");

        if (birdVisual != null)
        {
            birdAnimator = birdVisual.GetComponent<Animator>();
            birdRotation = birdVisual.GetComponent<BirdRotation>();
            hitShake = birdVisual.GetComponent<BirdHitShake>();
            hitFlash = birdVisual.GetComponent<BirdHitFlash>();

            // Stop wing animation before starting
            if (birdAnimator != null)
                birdAnimator.enabled = false;
        }

        if (Camera.main != null)
        {
            cameraShake = Camera.main.GetComponent<CameraShake>();
        }
    }

    void Update()
    {
        if (isDead) return;

        if (GameManager.Instance == null)
            return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            // Start game on first input
            if (!GameManager.Instance.IsStarted)
            {
                GameManager.Instance.StartGame();

                rb.gravityScale = originalGravity;

                if (birdAnimator != null)
                    birdAnimator.enabled = true;
            }

            // Bird jump (no jump sound)
            rb.linearVelocity = Vector2.up * jumpForce;
        }

        // Check boundaries after game starts
        if (GameManager.Instance.IsStarted)
        {
            if (transform.position.y < minY ||
                transform.position.y > maxY)
            {
                Die();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isDead && collision.gameObject.CompareTag("Pipe"))
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        // Collision sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHit();

        rb.linearVelocity = Vector2.zero;

        // Bird hit effects
        if (hitShake != null)
            hitShake.PlayShake();

        if (hitFlash != null)
            hitFlash.PlayFlash();

        // Camera shake
        if (cameraShake != null)
            cameraShake.PlayShake();

        // Stop flying animation and rotation
        if (birdAnimator != null)
            birdAnimator.enabled = false;

        if (birdRotation != null)
            birdRotation.enabled = false;

        StartCoroutine(DeathAnimation());
    }

    IEnumerator DeathAnimation()
    {
        rb.gravityScale = 0f;

        // Wait for bird hit shake
        float shakeTime = hitShake != null
            ? hitShake.shakeDuration
            : 0.15f;

        yield return new WaitForSecondsRealtime(shakeTime);

        // Start falling
        rb.gravityScale = originalGravity;
        rb.linearVelocity = new Vector2(0f, -2f);

        float elapsed = 0f;

        while (elapsed < deathDuration)
        {
            if (birdVisual != null)
            {
                birdVisual.Rotate(
                    0f,
                    0f,
                    -spinSpeed * Time.deltaTime
                );
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }
}
