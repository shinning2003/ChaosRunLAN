using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Core
{
    public class SpectatorMode : MonoBehaviour
    {
        public static SpectatorMode Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float switchInterval = 5f;
        [SerializeField] private bool autoSwitch = true;
        [SerializeField] private Camera spectatorCamera;
        [SerializeField] private float smoothFollowSpeed = 5f;

        private List<GameObject> players = new List<GameObject>();
        private int currentSpectateIndex = 0;
        private bool isSpectating;
        private float switchTimer;

        public event Action<int> OnSpectateChanged;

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
            if (!isSpectating) return;

            switchTimer -= Time.deltaTime;

            if (autoSwitch && switchTimer <= 0)
            {
                SwitchToNextPlayer();
                switchTimer = switchInterval;
            }

            FollowCurrentPlayer();
        }

        public void StartSpectating(List<GameObject> activePlayers)
        {
            players = activePlayers;
            currentSpectateIndex = 0;
            isSpectating = true;
            switchTimer = switchInterval;

            if (players.Count > 0)
            {
                FocusOnPlayer(0);
            }
        }

        public void StopSpectating()
        {
            isSpectating = false;
            players.Clear();
        }

        public void SwitchToNextPlayer()
        {
            if (players.Count == 0) return;

            currentSpectateIndex = (currentSpectateIndex + 1) % players.Count;
            FocusOnPlayer(currentSpectateIndex);
        }

        public void SwitchToPreviousPlayer()
        {
            if (players.Count == 0) return;

            currentSpectateIndex = (currentSpectateIndex - 1 + players.Count) % players.Count;
            FocusOnPlayer(currentSpectateIndex);
        }

        public void SwitchToPlayer(int index)
        {
            if (index >= 0 && index < players.Count)
            {
                currentSpectateIndex = index;
                FocusOnPlayer(index);
            }
        }

        private void FocusOnPlayer(int index)
        {
            if (index < 0 || index >= players.Count) return;

            GameObject target = players[index];
            if (target == null) return;

            if (spectatorCamera != null)
            {
                var follow = spectatorCamera.GetComponent<Utils.CameraFollow>();
                if (follow != null)
                {
                    follow.SetTarget(target.transform);
                }
            }

            OnSpectateChanged?.Invoke(index);
            Debug.Log($"Spectating: {target.name}");
        }

        private void FollowCurrentPlayer()
        {
            if (currentSpectateIndex < 0 || currentSpectateIndex >= players.Count) return;

            GameObject target = players[currentSpectateIndex];
            if (target == null) return;

            if (spectatorCamera != null)
            {
                Vector3 targetPos = target.transform.position + new Vector3(0, 2, -10);
                spectatorCamera.transform.position = Vector3.Lerp(
                    spectatorCamera.transform.position,
                    targetPos,
                    smoothFollowSpeed * Time.deltaTime
                );
            }
        }

        public bool IsSpectating() => isSpectating;
        public int GetCurrentSpectateIndex() => currentSpectateIndex;
        public string GetCurrentSpectateName()
        {
            if (currentSpectateIndex >= 0 && currentSpectateIndex < players.Count && players[currentSpectateIndex] != null)
            {
                return players[currentSpectateIndex].name;
            }
            return "Unknown";
        }
    }

    public class ReplaySystem : MonoBehaviour
    {
        public static ReplaySystem Instance { get; private set; }

        [Header("Recording")]
        [SerializeField] private int maxFrames = 3600;
        [SerializeField] private float playbackSpeed = 1f;

        private List<ReplayFrame> recordedFrames = new List<ReplayFrame>();
        private int currentPlaybackFrame = 0;
        private bool isRecording;
        private bool isPlaying;

        [Serializable]
        public struct ReplayFrame
        {
            public float timestamp;
            public int playerId;
            public Vector2 position;
            public Vector2 velocity;
            public float rotation;
            public bool isAlive;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartRecording()
        {
            recordedFrames.Clear();
            isRecording = true;
            Debug.Log("[Replay] Recording started");
        }

        public void StopRecording()
        {
            isRecording = false;
            Debug.Log($"[Replay] Recording stopped. {recordedFrames.Count} frames recorded");
        }

        public void RecordFrame(int playerId, Vector2 position, Vector2 velocity, float rotation, bool isAlive)
        {
            if (!isRecording) return;

            if (recordedFrames.Count >= maxFrames)
            {
                recordedFrames.RemoveAt(0);
            }

            recordedFrames.Add(new ReplayFrame
            {
                timestamp = Time.time,
                playerId = playerId,
                position = position,
                velocity = velocity,
                rotation = rotation,
                isAlive = isAlive
            });
        }

        public void StartPlayback()
        {
            if (recordedFrames.Count == 0) return;

            currentPlaybackFrame = 0;
            isPlaying = true;
            Debug.Log("[Replay] Playback started");
        }

        public void StopPlayback()
        {
            isPlaying = false;
            Debug.Log("[Replay] Playback stopped");
        }

        public void PausePlayback()
        {
            isPlaying = !isPlaying;
        }

        public void UpdatePlayback()
        {
            if (!isPlaying) return;

            currentPlaybackFrame++;
            if (currentPlaybackFrame >= recordedFrames.Count)
            {
                StopPlayback();
                return;
            }
        }

        public ReplayFrame GetFrame(int frameIndex)
        {
            if (frameIndex >= 0 && frameIndex < recordedFrames.Count)
            {
                return recordedFrames[frameIndex];
            }
            return default;
        }

        public int GetTotalFrames() => recordedFrames.Count;
        public bool IsRecording() => isRecording;
        public bool IsPlaying() => isPlaying;

        public void ClearReplay()
        {
            recordedFrames.Clear();
            isRecording = false;
            isPlaying = false;
        }
    }
}
