using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Core
{
    public class EffectApplier : MonoBehaviour, IEffectApplier
    {
        private Dictionary<Abilities.AbilityEffect, ActiveEffect> activeEffects = new Dictionary<Abilities.AbilityEffect, ActiveEffect>();
        private Rigidbody2D rb;
        private PlayerController controller;
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            controller = GetComponent<PlayerController>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            List<Abilities.AbilityEffect> toRemove = new List<Abilities.AbilityEffect>();

            foreach (var kvp in activeEffects)
            {
                kvp.Value.remainingTime -= Time.deltaTime;
                if (kvp.Value.remainingTime <= 0)
                {
                    toRemove.Add(kvp.Key);
                }
            }

            foreach (var effect in toRemove)
            {
                RemoveEffect(effect);
            }
        }

        public void ApplyEffect(Abilities.AbilityEffect effect, float duration, int sourceId)
        {
            if (activeEffects.ContainsKey(effect))
            {
                activeEffects[effect].remainingTime = duration;
                return;
            }

            ActiveEffect newEffect = new ActiveEffect
            {
                effect = effect,
                duration = duration,
                remainingTime = duration,
                sourceId = sourceId
            };

            activeEffects[effect] = newEffect;
            ApplyEffectLogic(effect);
        }

        public void RemoveEffect(Abilities.AbilityEffect effect)
        {
            if (activeEffects.ContainsKey(effect))
            {
                RemoveEffectLogic(effect);
                activeEffects.Remove(effect);
            }
        }

        public bool HasEffect(Abilities.AbilityEffect effect)
        {
            return activeEffects.ContainsKey(effect);
        }

        private void ApplyEffectLogic(Abilities.AbilityEffect effect)
        {
            switch (effect)
            {
                case Abilities.AbilityEffect.Frozen:
                    if (controller != null) controller.enabled = false;
                    if (spriteRenderer != null) spriteRenderer.color = new Color(0.5f, 0.8f, 1f, 1f);
                    break;

                case Abilities.AbilityEffect.Slowed:
                    if (controller != null)
                    {
                        Time.timeScale = 0.5f;
                    }
                    break;

                case Abilities.AbilityEffect.Stunned:
                    if (controller != null) controller.enabled = false;
                    break;

                case Abilities.AbilityEffect.Shielded:
                    if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.8f);
                    break;

                case Abilities.AbilityEffect.SpeedBoosted:
                    break;

                case Abilities.AbilityEffect.Invisible:
                    if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.2f);
                    break;

                case Abilities.AbilityEffect.GravityFlipped:
                    if (rb != null) rb.gravityScale = -rb.gravityScale;
                    break;

                case Abilities.AbilityEffect.Poisoned:
                    break;
            }
        }

        private void RemoveEffectLogic(Abilities.AbilityEffect effect)
        {
            switch (effect)
            {
                case Abilities.AbilityEffect.Frozen:
                    if (controller != null) controller.enabled = true;
                    if (spriteRenderer != null) spriteRenderer.color = Color.white;
                    break;

                case Abilities.AbilityEffect.Slowed:
                    Time.timeScale = 1f;
                    break;

                case Abilities.AbilityEffect.Stunned:
                    if (controller != null) controller.enabled = true;
                    break;

                case Abilities.AbilityEffect.Shielded:
                    if (spriteRenderer != null) spriteRenderer.color = Color.white;
                    break;

                case Abilities.AbilityEffect.Invisible:
                    if (spriteRenderer != null) spriteRenderer.color = Color.white;
                    break;

                case Abilities.AbilityEffect.GravityFlipped:
                    if (rb != null) rb.gravityScale = Mathf.Abs(rb.gravityScale);
                    break;
            }
        }

        public int GetActiveEffectCount()
        {
            return activeEffects.Count;
        }

        public Dictionary<Abilities.AbilityEffect, ActiveEffect> GetEffects()
        {
            return new Dictionary<Abilities.AbilityEffect, ActiveEffect>(activeEffects);
        }
    }

    public struct ActiveEffect
    {
        public Abilities.AbilityEffect effect;
        public float duration;
        public float remainingTime;
        public int sourceId;
    }
}
