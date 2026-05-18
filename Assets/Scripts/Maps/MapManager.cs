using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Maps
{
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance { get; private set; }

        [Header("Map Data")]
        [SerializeField] private List<MapData> availableMaps;
        [SerializeField] private MapData currentMap;

        [Header("Map Elements")]
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Transform[] movingPlatforms;
        [SerializeField] private Transform[] hazards;
        [SerializeField] private Transform[] boostPads;
        [SerializeField] private Transform[] collectibles;

        [Header("Random Events")]
        [SerializeField] private float eventInterval = 15f;
        [SerializeField] private float eventChance = 0.3f;

        private float eventTimer;
        private bool eventsEnabled = true;

        public event System.Action<RandomEventType> OnRandomEvent;

        public enum RandomEventType
        {
            None,
            GravityStorm,
            SpeedFrenzy,
            LowGravity,
            Earthquake,
            PowerSurge,
            FogOfWar,
            DoublePoints,
            WeaponRain,
            PlatformShuffle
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

        private void Start()
        {
            InitializeMapElements();
            eventTimer = eventInterval;
        }

        private void Update()
        {
            if (!eventsEnabled) return;

            eventTimer -= Time.deltaTime;
            if (eventTimer <= 0)
            {
                eventTimer = eventInterval;
                if (Random.value < eventChance)
                {
                    TriggerRandomEvent();
                }
            }

            UpdateMovingPlatforms();
        }

        public void LoadMap(string mapName)
        {
            foreach (var map in availableMaps)
            {
                if (map.MapName == mapName)
                {
                    currentMap = map;
                    break;
                }
            }

            if (currentMap == null && availableMaps.Count > 0)
            {
                currentMap = availableMaps[0];
            }

            InitializeMapElements();
        }

        private void InitializeMapElements()
        {
            if (currentMap == null) return;

            spawnPoints = currentMap.SpawnPoints;
            movingPlatforms = currentMap.MovingPlatforms;
            hazards = currentMap.Hazards;
            boostPads = currentMap.BoostPads;
            collectibles = currentMap.Collectibles;
        }

        private void UpdateMovingPlatforms()
        {
            foreach (var platform in movingPlatforms)
            {
                if (platform == null) continue;

                MovingPlatform mp = platform.GetComponent<MovingPlatform>();
                if (mp != null)
                {
                    mp.UpdatePlatform();
                }
            }
        }

        private void TriggerRandomEvent()
        {
            RandomEventType eventType = (RandomEventType)Random.Range(1, System.Enum.GetValues(typeof(RandomEventType)).Length);
            OnRandomEvent?.Invoke(eventType);

            switch (eventType)
            {
                case RandomEventType.GravityStorm:
                    Physics2D.gravity = new Vector2(Random.Range(-5f, 5f), -9.81f);
                    Invoke(nameof(ResetGravity), 10f);
                    break;

                case RandomEventType.SpeedFrenzy:
                    Time.timeScale = 1.5f;
                    Invoke(nameof(ResetTimeScale), 8f);
                    break;

                case RandomEventType.LowGravity:
                    Physics2D.gravity = new Vector2(0, -4f);
                    Invoke(nameof(ResetGravity), 15f);
                    break;

                case RandomEventType.DoublePoints:
                    Invoke(nameof(EndDoublePoints), 20f);
                    break;

                case RandomEventType.WeaponRain:
                    SpawnWeaponRain();
                    break;
            }

            Debug.Log($"[Map] Random Event: {eventType}");
        }

        private void ResetGravity()
        {
            Physics2D.gravity = new Vector2(0, -9.81f);
        }

        private void ResetTimeScale()
        {
            Time.timeScale = 1f;
        }

        private void EndDoublePoints()
        {
        }

        private void SpawnWeaponRain()
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 spawnPos = new Vector2(
                    Random.Range(-15f, 15f),
                    Random.Range(5f, 10f)
                );
                GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                pickup.transform.position = spawnPos;
                pickup.transform.localScale = Vector3.one * 0.5f;
                pickup.tag = "Collectible";

                Rigidbody2D rb = pickup.AddComponent<Rigidbody2D>();
                rb.gravityScale = 1f;

                PickupComponent pc = pickup.AddComponent<PickupComponent>();
                pc.PickupType = PickupType.Ability;
            }
        }

        public Transform[] GetSpawnPoints() => spawnPoints;
        public Transform GetRandomSpawnPoint()
        {
            if (spawnPoints == null || spawnPoints.Length == 0) return null;
            return spawnPoints[Random.Range(0, spawnPoints.Length)];
        }

        public MapData GetCurrentMap() => currentMap;

        public void EnableEvents(bool enabled)
        {
            eventsEnabled = enabled;
        }
    }

    [System.Serializable]
    public class MapData
    {
        public string MapName;
        public string Description;
        public Sprite MapPreview;
        public Transform[] SpawnPoints;
        public Transform[] MovingPlatforms;
        public Transform[] Hazards;
        public Transform[] BoostPads;
        public Transform[] Collectibles;
        public Color AmbientColor;
        public float HazardDamage = 10f;
        public int CollectibleCount = 20;
    }

    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private Vector2 moveDirection = Vector2.right;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float moveDistance = 5f;
        [SerializeField] private bool loop = true;

        private Vector2 startPos;
        private float moveTimer;

        private void Start()
        {
            startPos = transform.position;
        }

        public void UpdatePlatform()
        {
            moveTimer += Time.deltaTime * moveSpeed;

            float offset = loop
                ? Mathf.PingPong(moveTimer, moveDistance)
                : Mathf.Sin(moveTimer) * moveDistance;

            transform.position = startPos + (Vector2)moveDirection.normalized * offset;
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

    public class BoostPad : MonoBehaviour
    {
        [SerializeField] private float boostForce = 15f;
        [SerializeField] private Vector2 boostDirection = Vector2.up;
        [SerializeField] private float cooldown = 1f;
        [SerializeField] private GameObject visualEffect;

        private float cooldownTimer;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (cooldownTimer > 0) return;
            if (!other.CompareTag("Player")) return;

            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.AddForce(boostDirection.normalized * boostForce, ForceMode2D.Impulse);
            }

            cooldownTimer = cooldown;

            if (visualEffect != null)
            {
                Instantiate(visualEffect, transform.position, Quaternion.identity);
            }
        }

        private void Update()
        {
            if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;
        }
    }

    public class Hazard : MonoBehaviour
    {
        [SerializeField] private float damage = 10f;
        [SerializeField] private bool isMoving = false;
        [SerializeField] private Vector2 moveDirection;
        [SerializeField] private float moveSpeed;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Core.PlayerStats stats = other.GetComponent<Core.PlayerStats>();
                if (stats != null)
                {
                    stats.TakeDamage(damage, -1);
                }
            }
        }
    }

    public class PickupComponent : MonoBehaviour
    {
        public enum PickupType
        {
            Coin,
            Health,
            Ability,
            SpeedBoost,
            Shield
        }

        public PickupType PickupType;
        [SerializeField] private int value = 10;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            Core.PlayerStats stats = other.GetComponent<Core.PlayerStats>();
            if (stats != null)
            {
                switch (PickupType)
                {
                    case PickupType.Coin:
                        stats.AddCoins(value);
                        break;
                    case PickupType.Health:
                        stats.Heal(value);
                        break;
                    case PickupType.SpeedBoost:
                        Core.EffectApplier ea = other.GetComponent<Core.EffectApplier>();
                        if (ea != null) ea.ApplyEffect(Abilities.AbilityEffect.SpeedBoosted, 5f, -1);
                        break;
                    case PickupType.Shield:
                        Core.EffectApplier ea2 = other.GetComponent<Core.EffectApplier>();
                        if (ea2 != null) ea2.ApplyEffect(Abilities.AbilityEffect.Shielded, 5f, -1);
                        break;
                }
            }

            Destroy(gameObject);
        }
    }
}
