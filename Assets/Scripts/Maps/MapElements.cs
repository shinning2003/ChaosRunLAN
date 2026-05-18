using UnityEngine;

namespace ChaosRun.Maps
{
    public class FallingPlatform : MonoBehaviour
    {
        [SerializeField] private float fallDelay = 0.5f;
        [SerializeField] private float respawnTime = 5f;
        [SerializeField] private Vector2 respawnOffset;

        private Rigidbody2D rb;
        private Vector2 startPos;
        private bool hasTriggered;
        private bool isRespawning;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            startPos = transform.position;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (hasTriggered || isRespawning) return;
            if (!collision.gameObject.CompareTag("Player")) return;

            hasTriggered = true;
            Invoke(nameof(StartFall), fallDelay);
        }

        private void StartFall()
        {
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = 2f;
            }

            Invoke(nameof(Respawn), respawnTime);
        }

        private void Respawn()
        {
            isRespawning = true;
            hasTriggered = false;

            transform.position = (Vector2)startPos + respawnOffset;
            gameObject.SetActive(false);
            gameObject.SetActive(true);

            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Static;
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0;
            }

            transform.position = startPos;
            isRespawning = false;
        }
    }

    public class CrushingTrap : MonoBehaviour
    {
        [SerializeField] private float damage = 20f;
        [SerializeField] private float crushSpeed = 5f;
        [SerializeField] private float crushDistance = 3f;
        [SerializeField] private float resetSpeed = 2f;
        [SerializeField] private float triggerDelay = 1f;

        private Vector2 startPos;
        private bool isCrushing;
        private bool isResetting;
        private float crushTimer;

        private void Awake()
        {
            startPos = transform.position;
        }

        private void Update()
        {
            if (isCrushing)
            {
                crushTimer += Time.deltaTime;
                if (crushTimer >= triggerDelay)
                {
                    transform.position += Vector3.down * crushSpeed * Time.deltaTime;

                    if (transform.position.y <= startPos.y - crushDistance)
                    {
                        isCrushing = false;
                        isResetting = true;
                        crushTimer = 0;
                    }
                }
            }
            else if (isResetting)
            {
                transform.position = Vector2.MoveTowards(transform.position, startPos, resetSpeed * Time.deltaTime);

                if (Vector2.Distance(transform.position, startPos) < 0.01f)
                {
                    transform.position = startPos;
                    isResetting = false;
                }
            }
        }

        public void Trigger()
        {
            if (!isCrushing && !isResetting)
            {
                isCrushing = true;
                crushTimer = 0;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (isCrushing && crushTimer >= triggerDelay)
            {
                if (collision.gameObject.CompareTag("Player"))
                {
                    Core.PlayerStats stats = collision.gameObject.GetComponent<Core.PlayerStats>();
                    if (stats != null)
                    {
                        stats.TakeDamage(damage, -1);
                    }
                }
            }
        }
    }

    public class ConveyorBelt : MonoBehaviour
    {
        [SerializeField] private Vector2 moveDirection = Vector2.right;
        [SerializeField] private float moveSpeed = 3f;

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode2D.Force);
                }
            }
        }
    }

    public class DisappearingPlatform : MonoBehaviour
    {
        [SerializeField] private float visibleTime = 2f;
        [SerializeField] private float invisibleTime = 3f;
        [SerializeField] private float fadeDuration = 0.3f;

        private SpriteRenderer sr;
        private Collider2D col;
        private float timer;
        private bool isVisible = true;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            col = GetComponent<Collider2D>();
            timer = visibleTime;
        }

        private void Update()
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                isVisible = !isVisible;
                timer = isVisible ? visibleTime : invisibleTime;

                if (sr != null)
                {
                    sr.enabled = isVisible;
                }
                if (col != null)
                {
                    col.enabled = isVisible;
                }
            }
        }
    }

    public class SwingingPlatform : MonoBehaviour
    {
        [SerializeField] private float swingAngle = 45f;
        [SerializeField] private float swingSpeed = 1f;
        [SerializeField] private float ropeLength = 3f;

        private Vector2 pivotPoint;
        private float startAngle;

        private void Start()
        {
            pivotPoint = transform.position + Vector3.up * ropeLength;
            startAngle = -swingAngle / 2f;
        }

        private void Update()
        {
            float angle = startAngle + Mathf.Sin(Time.time * swingSpeed) * (swingAngle / 2f);
            float rad = angle * Mathf.Deg2Rad;

            transform.position = pivotPoint + new Vector2(
                Mathf.Sin(rad) * ropeLength,
                -Mathf.Cos(rad) * ropeLength
            );
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                collision.transform.SetParent(transform);
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                collision.transform.SetParent(null);
            }
        }
    }

    public class SpikeTrap : MonoBehaviour
    {
        [SerializeField] private float damage = 15f;
        [SerializeField] private float popUpSpeed = 3f;
        [SerializeField] private float retractSpeed = 2f;
        [SerializeField] private float triggerRange = 2f;
        [SerializeField] private float activeDuration = 2f;

        private Vector2 retractedPos;
        private Vector2 extendedPos;
        private bool isActive;
        private float activeTimer;
        private bool isExtended;

        private void Awake()
        {
            retractedPos = transform.position;
            extendedPos = transform.position + Vector3.up * 1f;
        }

        private void Update()
        {
            Collider2D[] players = Physics2D.OverlapCircleAll(transform.position, triggerRange);
            bool playerNearby = false;

            foreach (var col in players)
            {
                if (col.CompareTag("Player"))
                {
                    playerNearby = true;
                    break;
                }
            }

            if (playerNearby && !isActive && !isExtended)
            {
                isActive = true;
            }

            if (isActive && !isExtended)
            {
                transform.position = Vector2.MoveTowards(transform.position, extendedPos, popUpSpeed * Time.deltaTime);

                if (Vector2.Distance(transform.position, extendedPos) < 0.01f)
                {
                    transform.position = extendedPos;
                    isExtended = true;
                    activeTimer = activeDuration;
                }
            }

            if (isExtended)
            {
                activeTimer -= Time.deltaTime;

                if (activeTimer <= 0)
                {
                    isExtended = false;
                    isActive = false;
                }
            }

            if (!isActive && !isExtended)
            {
                transform.position = Vector2.MoveTowards(transform.position, retractedPos, retractSpeed * Time.deltaTime);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (isExtended && collision.gameObject.CompareTag("Player"))
            {
                Core.PlayerStats stats = collision.gameObject.GetComponent<Core.PlayerStats>();
                if (stats != null)
                {
                    stats.TakeDamage(damage, -1);
                }
            }
        }
    }
}
