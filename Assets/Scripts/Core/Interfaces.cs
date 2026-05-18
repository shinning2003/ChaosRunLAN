using UnityEngine;

namespace ChaosRun.Core
{
    public interface IDamageable
    {
        void TakeDamage(float amount, int attackerId);
        void Heal(float amount);
        float CurrentHealth { get; }
        float MaxHealth { get; }
        bool IsAlive { get; }
        int OwnerId { get; }
    }

    public interface IEffectApplier
    {
        void ApplyEffect(Abilities.AbilityEffect effect, float duration, int sourceId);
        void RemoveEffect(Abilities.AbilityEffect effect);
        bool HasEffect(Abilities.AbilityEffect effect);
    }
}
