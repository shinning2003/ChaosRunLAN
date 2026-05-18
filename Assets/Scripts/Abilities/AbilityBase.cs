using UnityEngine;

namespace ChaosRun.Abilities
{
    public enum AbilityType
    {
        Fireball = 0,
        FreezeTrap = 1,
        SpeedBoost = 2,
        Clone = 3,
        Shield = 4,
        Teleport = 5,
        Tornado = 6,
        EMPBlast = 7,
        RocketPunch = 8,
        LaserAttack = 9,
        GravityFlip = 10,
        TimeSlow = 11,
        DroneStrike = 12,
        Shockwave = 13,
        TrapMine = 14,
        StickyGlue = 15,
        PoisonCloud = 16,
        ThunderStrike = 17,
        SuperJump = 18,
        DashSlash = 19,
        SmokeBomb = 20,
        RageMode = 21,
        MagneticPull = 22,
        IceWall = 23,
        HomingMissile = 24
    }

    public abstract class AbilityBase : MonoBehaviour
    {
        [Header("Ability Info")]
        [SerializeField] protected AbilityType abilityType;
        [SerializeField] protected string abilityName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite abilityIcon;

        [Header("Stats")]
        [SerializeField] protected float cooldown = 5f;
        [SerializeField] protected float duration = 2f;
        [SerializeField] protected int manaCost = 1;
        [SerializeField] protected float range = 10f;
        [SerializeField] protected float damage = 10f;

        [Header("Effects")]
        [SerializeField] protected GameObject visualEffectPrefab;
        [SerializeField] protected AudioClip activationSound;
        [SerializeField] protected AudioClip impactSound;

        protected float cooldownTimer;
        protected bool isActive;
        protected GameObject owner;
        protected int ownerId;

        public AbilityType Type => abilityType;
        public string Name => abilityName;
        public float Cooldown => cooldown;
        public float CooldownTimer => cooldownTimer;
        public bool IsReady => cooldownTimer <= 0;
        public int ManaCost => manaCost;

        public virtual void Initialize(GameObject owner, int ownerId)
        {
            this.owner = owner;
            this.ownerId = ownerId;
            cooldownTimer = 0;
        }

        public virtual bool CanUse()
        {
            return IsReady && owner != null && owner.activeSelf;
        }

        public virtual void Use(Vector2 direction, Vector2 targetPosition)
        {
            if (!CanUse()) return;

            cooldownTimer = cooldown;
            isActive = true;

            PlayActivationEffect();
            ExecuteAbility(direction, targetPosition);
        }

        protected abstract void ExecuteAbility(Vector2 direction, Vector2 targetPosition);

        public virtual void UpdateCooldown(float delta)
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= delta;
            }
        }

        public virtual void Cancel()
        {
            isActive = false;
        }

        protected virtual void PlayActivationEffect()
        {
            if (visualEffectPrefab != null)
            {
                Instantiate(visualEffectPrefab, owner.transform.position, Quaternion.identity);
            }

            if (activationSound != null)
            {
                AudioSource.PlayClipAtPoint(activationSound, owner.transform.position);
            }
        }

        protected virtual void PlayImpactEffect(Vector2 position)
        {
            if (impactSound != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, (Vector3)position);
            }
        }

        protected void ApplyDamage(GameObject target, float amount)
        {
            if (target == null) return;

            IDamageable damageable = target.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(amount, ownerId);
            }
        }

        protected void ApplyEffect(GameObject target, AbilityEffect effect, float duration)
        {
            if (target == null) return;

            EffectApplier applier = target.GetComponent<EffectApplier>();
            if (applier != null)
            {
                applier.ApplyEffect(effect, duration, ownerId);
            }
        }
    }

    public enum AbilityEffect
    {
        None,
        Frozen,
        Slowed,
        Stunned,
        Poisoned,
        Shielded,
        SpeedBoosted,
        Invisible,
        GravityFlipped,
        Ragdolled,
        Silenced,
        Blinded
    }
}
