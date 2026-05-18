using UnityEngine;
using System.Collections.Generic;

namespace ChaosRun.Player
{
    public class PlayerAnimationController : MonoBehaviour
    {
        private Animator animator;
        private PlayerController controller;
        private SpriteRenderer spriteRenderer;

        [Header("Animation Parameters")]
        [SerializeField] private string moveParam = "IsMoving";
        [SerializeField] private string jumpParam = "IsJumping";
        [SerializeField] private string fallParam = "IsFalling";
        [SerializeField] private string slideParam = "IsSliding";
        [SerializeField] private string dashParam = "IsDashing";
        [SerializeField] private string hitParam = "IsHit";
        [SerializeField] private string deathParam = "IsDead";
        [SerializeField] private string speedParam = "Speed";

        [Header("Effects")]
        [SerializeField] private GameObject runDustEffect;
        [SerializeField] private GameObject jumpEffect;
        [SerializeField] private GameObject landEffect;
        [SerializeField] private GameObject dashEffect;
        [SerializeField] private GameObject slideEffect;
        [SerializeField] private GameObject hitEffect;
        [SerializeField] private GameObject deathEffect;

        private bool wasGrounded = true;
        private float lastYVelocity;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            controller = GetComponent<PlayerController>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (controller == null) return;

            UpdateMovementAnimation();
            UpdateJumpAnimation();
            UpdateSlideAnimation();
            UpdateDashAnimation();
            UpdateEffects();
        }

        private void UpdateMovementAnimation()
        {
            if (animator == null) return;

            bool isMoving = controller.IsMoving;
            animator.SetBool(moveParam, isMoving);

            if (isMoving && controller.IsLocalPlayer)
            {
                animator.SetFloat(speedParam, Mathf.Abs(controller.CurrentSpeed));
            }
        }

        private void UpdateJumpAnimation()
        {
            if (animator == null) return;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null) return;

            bool isJumping = rb.velocity.y > 0.1f;
            bool isFalling = rb.velocity.y < -0.1f;

            animator.SetBool(jumpParam, isJumping);
            animator.SetBool(fallParam, isFalling);

            if (isJumping && !wasGrounded && lastYVelocity <= 0)
            {
                PlayEffect(jumpEffect);
            }

            if (!isJumping && !isFalling && wasGrounded == false)
            {
                PlayEffect(landEffect);
            }

            wasGrounded = isJumping || isFalling;
            lastYVelocity = rb.velocity.y;
        }

        private void UpdateSlideAnimation()
        {
            if (animator == null) return;
            animator.SetBool(slideParam, false);
        }

        private void UpdateDashAnimation()
        {
            if (animator == null) return;
            animator.SetBool(dashParam, false);
        }

        private void UpdateEffects()
        {
            if (controller.IsMoving && controller.IsLocalPlayer)
            {
                if (Random.value < 0.1f)
                {
                    PlayEffect(runDustEffect);
                }
            }
        }

        public void PlayHitAnimation()
        {
            if (animator != null)
            {
                animator.SetTrigger(hitParam);
            }
            PlayEffect(hitEffect);
        }

        public void PlayDeathAnimation()
        {
            if (animator != null)
            {
                animator.SetTrigger(deathParam);
            }
            PlayEffect(deathEffect);
        }

        public void PlayEmoteAnimation(string emoteName)
        {
            if (animator != null)
            {
                animator.SetTrigger(emoteName);
            }
        }

        private void PlayEffect(GameObject effect)
        {
            if (effect != null)
            {
                Instantiate(effect, transform.position, Quaternion.identity);
            }
        }

        public void SetAnimatorController(RuntimeAnimatorController controller)
        {
            if (animator != null)
            {
                animator.runtimeAnimatorController = controller;
            }
        }
    }

    public class TrailRenderer2D : MonoBehaviour
    {
        [SerializeField] private float trailLength = 2f;
        [SerializeField] private float minWidth = 0.1f;
        [SerializeField] private float maxWidth = 0.3f;
        [SerializeField] private Color startColor = Color.white;
        [SerializeField] private Color endColor = new Color(1, 1, 1, 0);
        [SerializeField] private float minSpeed = 2f;

        private List<TrailPoint> points = new List<TrailPoint>();
        private LineRenderer lineRenderer;
        private Rigidbody2D rb;

        private struct TrailPoint
        {
            public Vector2 position;
            public float time;
        }

        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }

            lineRenderer.startWidth = minWidth;
            lineRenderer.endWidth = maxWidth;
            lineRenderer.startColor = startColor;
            lineRenderer.endColor = endColor;
            lineRenderer.positionCount = 0;

            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (rb == null) return;

            float speed = rb.velocity.magnitude;
            if (speed < minSpeed) return;

            points.Add(new TrailPoint
            {
                position = transform.position,
                time = Time.time
            });

            float cutoffTime = Time.time - trailLength;
            points.RemoveAll(p => p.time < cutoffTime);

            lineRenderer.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++)
            {
                lineRenderer.SetPosition(i, points[i].position);
            }
        }

        public void ClearTrail()
        {
            points.Clear();
            lineRenderer.positionCount = 0;
        }
    }

    public class PlayerNametag : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshPro nameText;
        [SerializeField] private string playerName;
        [SerializeField] private Color nameColor = Color.white;
        [SerializeField] private Vector3 offset = new Vector3(0, 1.5f, 0);

        private Camera mainCamera;

        private void Awake()
        {
            if (nameText == null)
            {
                nameText = GetComponentInChildren<TMPro.TextMeshPro>();
            }

            mainCamera = Camera.main;
            UpdateName();
        }

        private void Update()
        {
            if (mainCamera != null)
            {
                transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
            }

            transform.position = transform.parent.position + offset;
        }

        public void UpdateName()
        {
            if (nameText != null)
            {
                nameText.text = playerName;
                nameText.color = nameColor;
            }
        }

        public void SetPlayerName(string name)
        {
            playerName = name;
            UpdateName();
        }

        public void SetPlayerColor(Color color)
        {
            nameColor = color;
            UpdateName();
        }
    }
}
