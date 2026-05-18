using UnityEngine;

namespace ChaosRun.Abilities
{
    public class AbilityManager : MonoBehaviour
    {
        public static AbilityManager Instance { get; private set; }

        [SerializeField] private AbilityBase[] unlockedAbilities;
        [SerializeField] private AbilityBase[] equippedAbilities = new AbilityBase[3];

        private int currentAbilityIndex = 0;

        public AbilityBase CurrentAbility => equippedAbilities[currentAbilityIndex];
        public AbilityBase[] EquippedAbilities => equippedAbilities;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize(AbilityType[] abilityTypes)
        {
            for (int i = 0; i < abilityTypes.Length && i < equippedAbilities.Length; i++)
            {
                equippedAbilities[i] = CreateAbility(abilityTypes[i]);
            }
        }

        private AbilityBase CreateAbility(AbilityType type)
        {
            AbilityBase ability = type switch
            {
                AbilityType.Fireball => new FireballAbility(),
                AbilityType.FreezeTrap => new FreezeTrapAbility(),
                AbilityType.SpeedBoost => new SpeedBoostAbility(),
                AbilityType.Clone => new CloneAbility(),
                AbilityType.Shield => new ShieldAbility(),
                AbilityType.Teleport => new TeleportAbility(),
                AbilityType.Tornado => new TornadoAbility(),
                AbilityType.EMPBlast => new EMPBlastAbility(),
                AbilityType.RocketPunch => new RocketPunchAbility(),
                AbilityType.LaserAttack => new LaserAttackAbility(),
                AbilityType.GravityFlip => new GravityFlipAbility(),
                AbilityType.TimeSlow => new TimeSlowAbility(),
                AbilityType.DroneStrike => new DroneStrikeAbility(),
                AbilityType.Shockwave => new ShockwaveAbility(),
                AbilityType.TrapMine => new TrapMineAbility(),
                AbilityType.StickyGlue => new StickyGlueAbility(),
                AbilityType.PoisonCloud => new PoisonCloudAbility(),
                AbilityType.ThunderStrike => new ThunderStrikeAbility(),
                AbilityType.SuperJump => new SuperJumpAbility(),
                AbilityType.DashSlash => new DashSlashAbility(),
                AbilityType.SmokeBomb => new SmokeBombAbility(),
                AbilityType.RageMode => new RageModeAbility(),
                AbilityType.MagneticPull => new MagneticPullAbility(),
                AbilityType.IceWall => new IceWallAbility(),
                AbilityType.HomingMissile => new HomingMissileAbility(),
                _ => null
            };

            return ability;
        }

        public void UseCurrentAbility(Vector2 direction, Vector2 targetPosition)
        {
            if (CurrentAbility != null && CurrentAbility.CanUse())
            {
                CurrentAbility.Use(direction, targetPosition);
            }
        }

        public void UseAbilityByIndex(int index, Vector2 direction, Vector2 targetPosition)
        {
            if (index >= 0 && index < equippedAbilities.Length)
            {
                if (equippedAbilities[index] != null && equippedAbilities[index].CanUse())
                {
                    equippedAbilities[index].Use(direction, targetPosition);
                }
            }
        }

        public void UpdateAllCooldowns(float delta)
        {
            foreach (var ability in equippedAbilities)
            {
                ability?.UpdateCooldown(delta);
            }
        }

        public void EquipAbility(AbilityType type, int slot)
        {
            if (slot >= 0 && slot < equippedAbilities.Length)
            {
                equippedAbilities[slot] = CreateAbility(type);
            }
        }

        public void SetCurrentAbility(int index)
        {
            if (index >= 0 && index < equippedAbilities.Length)
            {
                currentAbilityIndex = index;
            }
        }

        public float GetCooldownPercent(int slot)
        {
            if (slot >= 0 && slot < equippedAbilities.Length && equippedAbilities[slot] != null)
            {
                float cd = equippedAbilities[slot].Cooldown;
                if (cd <= 0) return 1f;
                return 1f - (equippedAbilities[slot].CooldownTimer / cd);
            }
            return 1f;
        }
    }
}
