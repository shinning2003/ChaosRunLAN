using UnityEngine;

namespace ChaosRun.AI
{
    public class AIBotController : MonoBehaviour
    {
        [Header("Bot Info")]
        [SerializeField] private int botId;
        [SerializeField] private string botName = "Bot";
        [SerializeField] private AIDifficulty difficulty = AIDifficulty.Medium;

        [Header("Behavior")]
        [SerializeField] private float decisionInterval = 0.3f;
        [SerializeField] private float aggressionLevel = 0.5f;
        [SerializeField] private float avoidanceRadius = 3f;
        [SerializeField] private float collectRadius = 5f;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private float dashCooldown = 2f;

        private Player.PlayerController controller;
        private Core.PlayerStats stats;
        private Rigidbody2D rb;

        private float decisionTimer;
        private float dashTimer;
        private Vector2 targetDirection;
        private bool wantsJump;
        private bool wantsDash;
        private bool wantsSlide;

        private GameObject nearestPlayer;
        private GameObject nearestCollectible;
        private GameObject nearestThreat;

        public int BotId { get => botId; set => botId = value; }
        public string BotName { get => botName; set => botName = value; }

        public enum AIDifficulty
        {
            Easy,
            Medium,
            Hard
        }

        private void Awake()
        {
            controller = GetComponent<Player.PlayerController>();
            stats = GetComponent<Core.PlayerStats>();
            rb = GetComponent<Rigidbody2D>();

            if (controller != null)
            {
                controller.IsLocalPlayer = false;
                controller.PlayerId = botId;
            }

            switch (difficulty)
            {
                case AIDifficulty.Easy:
                    decisionInterval = 0.5f;
                    aggressionLevel = 0.3f;
                    moveSpeed = 5f;
                    break;
                case AIDifficulty.Medium:
                    decisionInterval = 0.3f;
                    aggressionLevel = 0.5f;
                    moveSpeed = 7f;
                    break;
                case AIDifficulty.Hard:
                    decisionInterval = 0.15f;
                    aggressionLevel = 0.8f;
                    moveSpeed = 9f;
                    break;
            }
        }

        private void Update()
        {
            decisionTimer -= Time.deltaTime;
            dashTimer -= Time.deltaTime;

            if (decisionTimer <= 0)
            {
                MakeDecision();
                decisionTimer = decisionInterval;
            }

            ApplyInput();
        }

        private void MakeDecision()
        {
            FindNearestTargets();

            if (nearestThreat != null && Vector2.Distance(transform.position, nearestThreat.transform.position) < avoidanceRadius)
            {
                AvoidThreat();
                return;
            }

            if (nearestCollectible != null && Vector2.Distance(transform.position, nearestCollectible.transform.position) < collectRadius)
            {
                MoveTowardsCollectible();
                return;
            }

            if (nearestPlayer != null && Random.value < aggressionLevel)
            {
                ChasePlayer();
                return;
            }

            PatrolMove();
        }

        private void FindNearestTargets()
        {
            nearestPlayer = null;
            nearestCollectible = null;
            nearestThreat = null;

            float nearestPlayerDist = float.MaxValue;
            float nearestCollectDist = float.MaxValue;
            float nearestThreatDist = float.MaxValue;

            Collider2D[] allColliders = Physics2D.OverlapCircleAll(transform.position, 20f);

            foreach (var col in allColliders)
            {
                if (col.gameObject == gameObject) continue;

                float dist = Vector2.Distance(transform.position, col.transform.position);

                if (col.CompareTag("Player"))
                {
                    if (dist < nearestPlayerDist)
                    {
                        nearestPlayerDist = dist;
                        nearestPlayer = col.gameObject;
                    }
                }
                else if (col.CompareTag("Collectible"))
                {
                    if (dist < nearestCollectDist)
                    {
                        nearestCollectDist = dist;
                        nearestCollectible = col.gameObject;
                    }
                }
                else if (col.CompareTag("Hazard") || col.CompareTag("Trap"))
                {
                    if (dist < nearestThreatDist)
                    {
                        nearestThreatDist = dist;
                        nearestThreat = col.gameObject;
                    }
                }
            }
        }

        private void AvoidThreat()
        {
            if (nearestThreat == null) return;

            Vector2 awayDir = (transform.position - nearestThreat.transform.position).normalized;
            targetDirection = awayDir;
            wantsJump = Random.value < 0.5f;
            wantsDash = dashTimer <= 0 && Random.value < 0.3f;

            if (wantsDash) dashTimer = dashCooldown;
        }

        private void MoveTowardsCollectible()
        {
            if (nearestCollectible == null) return;

            Vector2 dir = (nearestCollectible.transform.position - transform.position).normalized;
            targetDirection = dir;
            wantsJump = ShouldJumpForCollectible();
        }

        private bool ShouldJumpForCollectible()
        {
            if (nearestCollectible == null) return false;
            return nearestCollectible.transform.position.y > transform.position.y + 1f;
        }

        private void ChasePlayer()
        {
            if (nearestPlayer == null) return;

            Vector2 dir = (nearestPlayer.transform.position - transform.position).normalized;
            targetDirection = dir;

            if (nearestPlayer.transform.position.y > transform.position.y + 1f)
            {
                wantsJump = true;
            }

            float dist = Vector2.Distance(transform.position, nearestPlayer.transform.position);
            if (dist < 5f && dashTimer <= 0)
            {
                wantsDash = true;
                dashTimer = dashCooldown;
            }
        }

        private void PatrolMove()
        {
            targetDirection = new Vector2(Random.Range(-1f, 1f), 0).normalized;
            wantsJump = Random.value < 0.2f;
            wantsSlide = Random.value < 0.1f;
        }

        private void ApplyInput()
        {
            if (controller == null) return;

            controller.SetInput(
                targetDirection.x,
                wantsJump,
                wantsSlide,
                wantsDash
            );

            wantsJump = false;
            wantsDash = false;
            wantsSlide = false;
        }

        public void SetDifficulty(AIDifficulty newDifficulty)
        {
            difficulty = newDifficulty;

            switch (difficulty)
            {
                case AIDifficulty.Easy:
                    decisionInterval = 0.5f;
                    aggressionLevel = 0.3f;
                    moveSpeed = 5f;
                    break;
                case AIDifficulty.Medium:
                    decisionInterval = 0.3f;
                    aggressionLevel = 0.5f;
                    moveSpeed = 7f;
                    break;
                case AIDifficulty.Hard:
                    decisionInterval = 0.15f;
                    aggressionLevel = 0.8f;
                    moveSpeed = 9f;
                    break;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, collectRadius);
        }
    }
}
