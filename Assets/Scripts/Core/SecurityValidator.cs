using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Core
{
    public class SecurityValidator : MonoBehaviour
    {
        public static SecurityValidator Instance { get; private set; }

        [Header("Validation Settings")]
        [SerializeField] private float maxMovementSpeed = 25f;
        [SerializeField] private float maxJumpForce = 30f;
        [SerializeField] private float maxDamagePerHit = 50f;
        [SerializeField] private float minAbilityCooldown = 0.5f;
        [SerializeField] private float positionCheckInterval = 1f;
        [SerializeField] private float maxPositionDelta = 10f;

        private Dictionary<int, PlayerValidationData> playerValidations = new Dictionary<int, PlayerValidationData>();
        private float positionCheckTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            positionCheckTimer -= Time.deltaTime;
            if (positionCheckTimer <= 0)
            {
                positionCheckTimer = positionCheckInterval;
                ValidateAllPositions();
            }
        }

        public void RegisterPlayer(int playerId, GameObject playerObj)
        {
            if (!playerValidations.ContainsKey(playerId))
            {
                playerValidations[playerId] = new PlayerValidationData
                {
                    PlayerId = playerId,
                    LastPosition = playerObj.transform.position,
                    LastCheckTime = Time.time,
                    ViolationCount = 0,
                    IsKicked = false
                };
            }
        }

        public bool ValidateMovement(int playerId, Vector2 newPosition, float deltaTime)
        {
            if (!playerValidations.ContainsKey(playerId)) return true;

            var data = playerValidations[playerId];
            float distance = Vector2.Distance(data.LastPosition, newPosition);
            float speed = distance / Mathf.Max(deltaTime, 0.01f);

            if (speed > maxMovementSpeed)
            {
                data.ViolationCount++;
                Debug.LogWarning($"[Security] Player {playerId} movement speed violation: {speed:F1} > {maxMovementSpeed}");

                if (data.ViolationCount >= 5)
                {
                    KickPlayer(playerId, "Speed hacking detected");
                    return false;
                }

                return false;
            }

            data.LastPosition = newPosition;
            data.LastCheckTime = Time.time;
            playerValidations[playerId] = data;

            return true;
        }

        public bool ValidateDamage(int playerId, float damage)
        {
            if (damage > maxDamagePerHit)
            {
                Debug.LogWarning($"[Security] Player {playerId} damage violation: {damage} > {maxDamagePerHit}");
                return false;
            }
            return true;
        }

        public bool ValidateAbilityCooldown(int playerId, float cooldown)
        {
            if (cooldown < minAbilityCooldown)
            {
                Debug.LogWarning($"[Security] Player {playerId} cooldown violation: {cooldown} < {minAbilityCooldown}");
                return false;
            }
            return true;
        }

        public bool ValidateJumpForce(int playerId, float force)
        {
            if (force > maxJumpForce)
            {
                Debug.LogWarning($"[Security] Player {playerId} jump force violation: {force} > {maxJumpForce}");
                return false;
            }
            return true;
        }

        private void ValidateAllPositions()
        {
            foreach (var kvp in playerValidations)
            {
                if (kvp.Value.IsKicked) continue;

                GameObject playerObj = Network.NetworkManager.Instance != null ? null : null;
                if (playerObj != null)
                {
                    float distance = Vector2.Distance(kvp.Value.LastPosition, playerObj.transform.position);
                    if (distance > maxPositionDelta)
                    {
                        kvp.Value.ViolationCount++;
                        Debug.LogWarning($"[Security] Player {kvp.Key} position teleport detected: {distance:F1}");

                        if (kvp.Value.ViolationCount >= 3)
                        {
                            KickPlayer(kvp.Key, "Position manipulation detected");
                        }
                    }
                }
            }
        }

        public void KickPlayer(int playerId, string reason)
        {
            if (playerValidations.ContainsKey(playerId))
            {
                var data = playerValidations[playerId];
                data.IsKicked = true;
                playerValidations[playerId] = data;

                Debug.Log($"[Security] Kicked player {playerId}: {reason}");

                Network.NetworkManager.Instance?.SendMessage(
                    (int)Network.MessageTypes.Disconnect,
                    $"Kicked: {reason}",
                    playerId
                );

                Network.ServerManager.Instance?.RemovePlayer(playerId);
            }
        }

        public void RemovePlayer(int playerId)
        {
            if (playerValidations.ContainsKey(playerId))
            {
                playerValidations.Remove(playerId);
            }
        }

        public void HandleDisconnect(int playerId)
        {
            Debug.Log($"[Security] Player {playerId} disconnected");
            RemovePlayer(playerId);
        }

        public void HandleReconnect(int playerId)
        {
            Debug.Log($"[Security] Player {playerId} reconnected");
            if (playerValidations.ContainsKey(playerId))
            {
                var data = playerValidations[playerId];
                data.ViolationCount = Mathf.Max(0, data.ViolationCount - 2);
                playerValidations[playerId] = data;
            }
        }

        public int GetViolationCount(int playerId)
        {
            return playerValidations.ContainsKey(playerId) ? playerValidations[playerId].ViolationCount : 0;
        }

        public bool IsPlayerKicked(int playerId)
        {
            return playerValidations.ContainsKey(playerId) && playerValidations[playerId].IsKicked;
        }
    }

    public struct PlayerValidationData
    {
        public int PlayerId;
        public Vector2 LastPosition;
        public float LastCheckTime;
        public int ViolationCount;
        public bool IsKicked;
    }
}
