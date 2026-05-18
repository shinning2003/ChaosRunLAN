using UnityEngine;

namespace ChaosRun.Player
{
    public class PlayerNetworkSync : MonoBehaviour
    {
        [Header("Sync Settings")]
        [SerializeField] private float syncRate = 20f;
        [SerializeField] private float positionThreshold = 0.1f;
        [SerializeField] private float rotationThreshold = 1f;
        [SerializeField] private bool syncVelocity = true;

        [Header("Smoothing")]
        [SerializeField] private float positionSmoothing = 10f;
        [SerializeField] private float velocitySmoothing = 5f;

        private PlayerController controller;
        private Rigidbody2D rb;
        private float syncTimer;
        private Vector2 lastSentPosition;
        private Vector2 lastSentVelocity;

        private Vector2 targetPosition;
        private Vector2 targetVelocity;
        private bool isRemotePlayer;

        public int PlayerId { get; set; }
        public bool IsRemotePlayer
        {
            get => isRemotePlayer;
            set
            {
                isRemotePlayer = value;
                if (isRemotePlayer && controller != null)
                {
                    controller.enabled = false;
                }
            }
        }

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            rb = GetComponent<Rigidbody2D>();
            targetPosition = transform.position;
        }

        private void Update()
        {
            if (!isRemotePlayer)
            {
                SyncLocalPlayer();
            }
            else
            {
                SmoothRemotePlayer();
            }
        }

        private void SyncLocalPlayer()
        {
            syncTimer += Time.deltaTime;

            if (syncTimer < 1f / syncRate) return;

            syncTimer = 0;

            Vector2 currentPosition = transform.position;
            Vector2 currentVelocity = rb != null ? rb.velocity : Vector2.zero;

            float posDelta = Vector2.Distance(currentPosition, lastSentPosition);
            float velDelta = syncVelocity ? Vector2.Distance(currentVelocity, lastSentVelocity) : 0;

            if (posDelta > positionThreshold || velDelta > positionThreshold)
            {
                SendState(currentPosition, currentVelocity);
                lastSentPosition = currentPosition;
                lastSentVelocity = currentVelocity;
            }
        }

        private void SendState(Vector2 position, Vector2 velocity)
        {
            string data = Network.MessageSerializer.SerializePlayerState(
                PlayerId,
                position,
                velocity,
                GetComponent<Core.PlayerStats>()?.CurrentHealth ?? 100,
                GetComponent<Core.PlayerStats>()?.Score ?? 0,
                0
            );

            Network.NetworkManager.Instance?.SendMessage(
                (int)Network.MessageTypes.PlayerState,
                data
            );
        }

        private void SmoothRemotePlayer()
        {
            transform.position = Vector2.Lerp(transform.position, targetPosition, positionSmoothing * Time.deltaTime);

            if (rb != null && syncVelocity)
            {
                rb.velocity = Vector2.Lerp(rb.velocity, targetVelocity, velocitySmoothing * Time.deltaTime);
            }
        }

        public void ReceiveState(Network.PlayerStateData stateData)
        {
            targetPosition = stateData.Position;
            targetVelocity = stateData.Velocity;

            if (GetComponent<Core.PlayerStats>() != null)
            {
                // Health sync handled by stats component
            }
        }

        public void TeleportTo(Vector2 position)
        {
            transform.position = position;
            targetPosition = position;

            if (rb != null)
            {
                rb.position = position;
            }
        }

        public void ResetSync()
        {
            lastSentPosition = transform.position;
            lastSentVelocity = rb != null ? rb.velocity : Vector2.zero;
            targetPosition = transform.position;
            targetVelocity = Vector2.zero;
            syncTimer = 0;
        }
    }
}
