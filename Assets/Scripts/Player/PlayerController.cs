using UnityEngine;

namespace ChaosRun.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float runSpeed = 12f;
        [SerializeField] private float acceleration = 20f;
        [SerializeField] private float deceleration = 15f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 15f;
        [SerializeField] private float wallJumpForce = 12f;
        [SerializeField] private float wallJumpXMultiplier = 1.5f;
        [SerializeField] private int maxJumps = 2;
        [SerializeField] private float coyoteTime = 0.15f;
        [SerializeField] private float jumpBufferTime = 0.1f;

        [Header("Slide")]
        [SerializeField] private float slideDuration = 0.8f;
        [SerializeField] private float slideSpeedMultiplier = 1.3f;
        [SerializeField] private float slideColliderHeight = 0.5f;

        [Header("Dash")]
        [SerializeField] private float dashSpeed = 25f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashCooldown = 1f;
        [SerializeField] private int maxDashes = 1;

        [Header("References")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask wallLayer;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private float wallCheckDistance = 0.5f;

        private Rigidbody2D rb;
        private Collider2D col;
        private CapsuleCollider2D capsuleCol;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private float horizontalInput;
        private bool jumpPressed;
        private bool slidePressed;
        private bool dashPressed;

        private int jumpsRemaining;
        private bool isGrounded;
        private bool isSliding;
        private bool isDashing;
        private bool isWallSliding;
        private bool isOnWall;
        private int wallDirection;

        private float coyoteTimeCounter;
        private float jumpBufferCounter;
        private float slideTimer;
        private float dashTimer;
        private float dashCooldownTimer;
        private int dashesRemaining;

        private Vector2 originalColliderSize;
        private Vector2 originalColliderOffset;
        private float originalColliderHeight;

        public int PlayerId { get; set; }
        public bool IsLocalPlayer { get; set; }

        public float CurrentSpeed => rb.velocity.x;
        public bool IsMoving => Mathf.Abs(rb.velocity.x) > 0.1f;
        public bool CanAct => !isSliding && !isDashing;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            capsuleCol = GetComponent<CapsuleCollider2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (capsuleCol != null)
            {
                originalColliderSize = capsuleCol.size;
                originalColliderOffset = capsuleCol.offset;
                originalColliderHeight = capsuleCol.size.y;
            }
        }

        private void Update()
        {
            if (!IsLocalPlayer) return;

            HandleInput();
            UpdateTimers();
            CheckGrounded();
            CheckWall();
        }

        private void FixedUpdate()
        {
            if (isDashing)
            {
                HandleDash();
                return;
            }

            if (isSliding)
            {
                HandleSlide();
                return;
            }

            HandleMovement();
            HandleJump();
            HandleWallSlide();
        }

        private void HandleInput()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump"))
            {
                jumpPressed = true;
                jumpBufferCounter = jumpBufferTime;
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                slidePressed = true;
            }

            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.X))
            {
                dashPressed = true;
            }
        }

        private void UpdateTimers()
        {
            if (jumpBufferCounter > 0) jumpBufferCounter -= Time.deltaTime;
            if (dashCooldownTimer > 0) dashCooldownTimer -= Time.deltaTime;
            if (slideTimer > 0) slideTimer -= Time.deltaTime;
            else if (isSliding) EndSlide();
            if (dashTimer > 0) dashTimer -= Time.deltaTime;
            else if (isDashing) EndDash();
        }

        private void CheckGrounded()
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            if (isGrounded)
            {
                coyoteTimeCounter = coyoteTime;
                jumpsRemaining = maxJumps;
                dashesRemaining = maxDashes;
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
            }
        }

        private void CheckWall()
        {
            isOnWall = false;
            wallDirection = 0;

            Vector2 rightCheck = transform.position + Vector3.right * wallCheckDistance;
            Vector2 leftCheck = transform.position + Vector3.left * wallCheckDistance;

            if (Physics2D.OverlapCircle(rightCheck, 0.2f, wallLayer))
            {
                isOnWall = true;
                wallDirection = 1;
            }
            else if (Physics2D.OverlapCircle(leftCheck, 0.2f, wallLayer))
            {
                isOnWall = true;
                wallDirection = -1;
            }
        }

        private void HandleMovement()
        {
            float targetSpeed = horizontalInput * moveSpeed;
            float currentSpeed = rb.velocity.x;

            float accel = horizontalInput != 0 ? acceleration : deceleration;
            float newSpeed = Mathf.Lerp(currentSpeed, targetSpeed, accel * Time.fixedDeltaTime);

            rb.velocity = new Vector2(newSpeed, rb.velocity.y);

            if (horizontalInput != 0)
            {
                spriteRenderer.flipX = horizontalInput < 0;
            }
        }

        private void HandleJump()
        {
            if (jumpBufferCounter > 0 && coyoteTimeCounter > 0)
            {
                PerformJump(jumpForce);
                jumpBufferCounter = 0;
                jumpPressed = false;
                return;
            }

            if (jumpPressed && jumpsRemaining > 0 && !isGrounded)
            {
                PerformJump(jumpForce * 0.9f);
                jumpsRemaining--;
                jumpPressed = false;
                return;
            }

            if (jumpPressed && isOnWall && !isGrounded)
            {
                PerformWallJump();
                jumpPressed = false;
                return;
            }

            jumpPressed = false;
        }

        private void PerformJump(float force)
        {
            rb.velocity = new Vector2(rb.velocity.x, force);
            coyoteTimeCounter = 0;
        }

        private void PerformWallJump()
        {
            Vector2 jumpDir = new Vector2(-wallDirection * wallJumpXMultiplier, 1f).normalized;
            rb.velocity = new Vector2(jumpDir.x * wallJumpForce, wallJumpForce);
            jumpsRemaining = maxJumps;
        }

        private void HandleWallSlide()
        {
            isWallSliding = isOnWall && !isGrounded && horizontalInput == wallDirection && rb.velocity.y < 0;

            if (isWallSliding)
            {
                rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -2f));
            }
        }

        public void StartSlide()
        {
            if (!CanAct || !isGrounded) return;

            isSliding = true;
            slideTimer = slideDuration;

            if (capsuleCol != null)
            {
                capsuleCol.size = new Vector2(originalColliderSize.x, slideColliderHeight);
                capsuleCol.offset = new Vector2(originalColliderOffset.x, -originalColliderHeight / 2 + slideColliderHeight / 2);
            }

            rb.velocity = new Vector2(rb.velocity.x * slideSpeedMultiplier, rb.velocity.y);
        }

        private void HandleSlide()
        {
            rb.velocity = new Vector2(rb.velocity.x * 0.98f, rb.velocity.y);
        }

        private void EndSlide()
        {
            isSliding = false;

            if (capsuleCol != null)
            {
                capsuleCol.size = originalColliderSize;
                capsuleCol.offset = originalColliderOffset;
            }
        }

        public void StartDash()
        {
            if (!CanAct || dashesRemaining <= 0 || dashCooldownTimer > 0) return;

            isDashing = true;
            dashTimer = dashDuration;
            dashesRemaining--;
            dashCooldownTimer = dashCooldown;
        }

        private void HandleDash()
        {
            float dir = spriteRenderer.flipX ? -1 : 1;
            rb.velocity = new Vector2(dir * dashSpeed, 0);
        }

        private void EndDash()
        {
            isDashing = false;
            rb.velocity = new Vector2(rb.velocity.x * 0.5f, rb.velocity.y);
        }

        public void SetInput(float hInput, bool jump, bool slide, bool dash)
        {
            horizontalInput = hInput;

            if (jump)
            {
                jumpPressed = true;
                jumpBufferCounter = jumpBufferTime;
            }
            if (slide) slidePressed = true;
            if (dash) dashPressed = true;
        }

        public void ResetState()
        {
            jumpsRemaining = maxJumps;
            dashesRemaining = maxDashes;
            isSliding = false;
            isDashing = false;
            isWallSliding = false;
            slideTimer = 0;
            dashTimer = 0;
            dashCooldownTimer = 0;

            if (capsuleCol != null)
            {
                capsuleCol.size = originalColliderSize;
                capsuleCol.offset = originalColliderOffset;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
        }
    }
}
