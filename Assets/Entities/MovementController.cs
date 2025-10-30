using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    [Header("Jump Settings")]
    public float rayDistance = 0.4f;
    public float rayOffsetY = -0.2f;
    public float jumpForceX = 2.0f;
    public float jumpForceY = 6.0f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Entity entity;
    private SpriteRenderer spriteRenderer;

    private bool isMoving = false;
    private bool isGrounded = false;
    private bool isJumping = false;
    private bool jumpPending = false;
    private bool obstaclePreviouslyDetected = false;

    private float originalSpeed;
    private float currentSpeedMultiplier = 1f;
    private Coroutine slowdownCoroutine;

    // Новый список активных постоянных замедлений
    private readonly List<float> activePermanentSlows = new List<float>();

    public bool IsGrounded => isGrounded;
    public bool IsJumping => isJumping;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        entity = GetComponent<Entity>();
        originalSpeed = moveSpeed;
    }

    void FixedUpdate()
    {
        entity.animator.SetBool("IsMoving", isMoving);
    }

    public void Move(Vector2 direction)
    {
        if (!isMoving || isJumping || jumpPending)
            return;

        rb.linearVelocityX = direction.x * moveSpeed;
        spriteRenderer.flipX = direction.x < 0f;
    }

    public void StopMovement()
    {
        isMoving = false;
        rb.linearVelocityX = 0f;
    }

    public void ResumeMovement()
    {
        isMoving = true;
    }

    public void DetectAndHandleObstacle(Vector2 direction)
    {
        Vector2 rayOrigin = new Vector2(transform.position.x, transform.position.y + rayOffsetY);
        Vector2 rayDir = new Vector2(Mathf.Sign(direction.x), 0f);

        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, rayDir, rayDistance, groundLayer);
        bool obstacleDetected = hit.collider != null;

        Debug.DrawLine(rayOrigin, rayOrigin + rayDir * rayDistance, obstacleDetected ? Color.red : Color.green);

        if (obstacleDetected)
        {
            obstaclePreviouslyDetected = true;

            if (isGrounded && !isJumping)
            {
                JumpUp();
            }
            else if (!isGrounded && !jumpPending)
            {
                jumpPending = true;
                Invoke(nameof(TryJumpAfterFall), 0.2f);
            }
        }
        else if (obstaclePreviouslyDetected && isJumping)
        {
            AddForwardImpulse(direction);
            obstaclePreviouslyDetected = false;
        }
    }

    private void JumpUp()
    {
        if (!isGrounded)
            return;

        isJumping = true;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForceY);
    }

    private void AddForwardImpulse(Vector2 direction)
    {
        Vector2 forwardBoost = new Vector2(Mathf.Sign(direction.x) * jumpForceX, 0f);
        rb.AddForce(forwardBoost, ForceMode2D.Impulse);
        Invoke(nameof(EnsureFallingAfterImpulse), 1f);
    }

    private void EnsureFallingAfterImpulse()
    {
        if (!isGrounded)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            rb.AddForce(Vector2.down * 2f, ForceMode2D.Impulse);
        }
    }

    private void TryJumpAfterFall()
    {
        if (isGrounded)
        {
            jumpPending = false;
            isJumping = false;
        }
        else
        {
            Invoke(nameof(TryJumpAfterFall), 0.1f);
        }
    }

    // === Методы для триггера земли ===
    public void OnGroundEnter(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            isGrounded = true;
            isJumping = false;
            jumpPending = false;
        }
    }

    public void OnGroundExit(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            isGrounded = false;
        }
    }

    // === Временное замедление ===
    public void ApplySlowdown(float factor, float duration)
    {
        if (slowdownCoroutine != null)
            StopCoroutine(slowdownCoroutine);

        slowdownCoroutine = StartCoroutine(SlowdownCoroutine(factor, duration));
    }

    private IEnumerator SlowdownCoroutine(float factor, float duration)
    {
        float previousMultiplier = currentSpeedMultiplier;
        currentSpeedMultiplier = Mathf.Min(currentSpeedMultiplier, factor);
        RecalculateSpeed();

        yield return new WaitForSeconds(duration);

        currentSpeedMultiplier = previousMultiplier;
        RecalculateSpeed();
        slowdownCoroutine = null;
    }

    // === Постоянное замедление (корректная система с несколькими источниками) ===
    public void ApplyPermanentSlow(float multiplier)
    {
        if (!activePermanentSlows.Contains(multiplier))
        {
            activePermanentSlows.Add(multiplier);
            UpdatePermanentSlows();
        }
    }

    public void RemovePermanentSlow(float multiplier)
    {
        if (activePermanentSlows.Contains(multiplier))
        {
            activePermanentSlows.Remove(multiplier);
            UpdatePermanentSlows();
        }
    }

    private void UpdatePermanentSlows()
    {
        if (activePermanentSlows.Count == 0)
            currentSpeedMultiplier = 1f;
        else
            currentSpeedMultiplier = Mathf.Min(activePermanentSlows.ToArray());

        RecalculateSpeed();
    }

    // === Вспомогательный метод ===
    private void RecalculateSpeed()
    {
        moveSpeed = originalSpeed * currentSpeedMultiplier;
    }
}
