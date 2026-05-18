using UnityEngine;

namespace ChaosRun.Core
{
    public class PlayerStats : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private float maxHealth = 100f;
        private float currentHealth;

        [Header("Stats")]
        [SerializeField] private float baseMoveSpeed = 8f;
        [SerializeField] private float baseJumpForce = 15f;

        [Header("Multipliers")]
        public float damageMultiplier = 1f;
        public float moveSpeedMultiplier = 1f;
        public float defenseMultiplier = 1f;

        [Header("Score")]
        [SerializeField] private int score;
        [SerializeField] private int coins;
        [SerializeField] private int kills;
        [SerializeField] private int deaths;

        public int OwnerId { get; set; }
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsAlive => currentHealth > 0;
        public int Score => score;
        public int Coins => coins;
        public int Kills => kills;
        public int Deaths => deaths;

        public event System.Action<float, float> OnHealthChanged;
        public event System.Action<int> OnPlayerDied;
        public event System.Action<int, int> OnScoreChanged;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount, int attackerId)
        {
            if (!IsAlive) return;

            float actualDamage = amount * (1f / defenseMultiplier);
            currentHealth = Mathf.Max(0, currentHealth - actualDamage);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                Die(attackerId);
            }
        }

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void AddScore(int amount)
        {
            score += amount;
            OnScoreChanged?.Invoke(score, coins);
        }

        public void AddCoins(int amount)
        {
            coins += amount;
            OnScoreChanged?.Invoke(score, coins);
        }

        public void AddKill()
        {
            kills++;
        }

        public void AddDeath()
        {
            deaths++;
        }

        private void Die(int killerId)
        {
            AddDeath();
            OnPlayerDied?.Invoke(killerId);

            Invoke(nameof(Respawn), 3f);
        }

        private void Respawn()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            Vector3 spawnPoint = GameManager.Instance?.GetRandomSpawnPoint() ?? Vector3.zero;
            transform.position = spawnPoint;
        }

        public void ResetStats()
        {
            currentHealth = maxHealth;
            score = 0;
            coins = 0;
            kills = 0;
            deaths = 0;
            damageMultiplier = 1f;
            moveSpeedMultiplier = 1f;
            defenseMultiplier = 1f;
        }

        public void SetMaxHealth(float health)
        {
            maxHealth = health;
            currentHealth = health;
        }
    }
}
