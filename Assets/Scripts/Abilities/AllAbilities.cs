using UnityEngine;

namespace ChaosRun.Abilities
{
    public class FireballAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Vector2 spawnPos = (Vector2)owner.transform.position + direction * 1f;
            GameObject fireball = new GameObject("Fireball");
            fireball.transform.position = spawnPos;

            Rigidbody2D rb = fireball.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.velocity = direction.normalized * 20f;

            CircleCollider2D col = fireball.AddComponent<CircleCollider2D>();
            col.radius = 0.3f;
            col.isTrigger = true;

            FireballProjectile proj = fireball.AddComponent<FireballProjectile>();
            proj.ownerId = ownerId;
            proj.damage = damage;
            proj.range = range;
            proj.spawnPos = spawnPos;

            ParticleSystem ps = fireball.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = new Color(1f, 0.4f, 0f);
            main.startSize = 0.5f;
            main.duration = 1f;
        }
    }

    public class FireballProjectile : MonoBehaviour
    {
        public int ownerId;
        public float damage;
        public float range;
        public Vector2 spawnPos;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                IDamageable dmg = other.GetComponent<IDamageable>();
                if (dmg != null) dmg.TakeDamage(damage, ownerId);
            }
            Explode();
        }

        private void Update()
        {
            if (Vector2.Distance(spawnPos, transform.position) > range)
            {
                Explode();
            }
        }

        private void Explode()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2f);
            foreach (var hit in hits)
            {
                IDamageable dmg = hit.GetComponent<IDamageable>();
                if (dmg != null) dmg.TakeDamage(damage * 0.5f, ownerId);
            }
            Destroy(gameObject);
        }
    }

    public class FreezeTrapAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            GameObject trap = new GameObject("FreezeTrap");
            trap.transform.position = targetPosition;

            CircleCollider2D col = trap.AddComponent<CircleCollider2D>();
            col.radius = 1.5f;
            col.isTrigger = true;

            FreezeTrapComponent ft = trap.AddComponent<FreezeTrapComponent>();
            ft.ownerId = ownerId;
            ft.duration = duration;
            ft.damage = damage;

            Destroy(trap, 10f);
        }
    }

    public class FreezeTrapComponent : MonoBehaviour
    {
        public int ownerId;
        public float duration;
        public float damage;
        private bool triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggered || !other.CompareTag("Player")) return;
            triggered = true;

            IDamageable dmg = other.GetComponent<IDamageable>();
            if (dmg != null) dmg.TakeDamage(damage, ownerId);

            EffectApplier ea = other.GetComponent<EffectApplier>();
            if (ea != null) ea.ApplyEffect(AbilityEffect.Frozen, duration, ownerId);

            Destroy(gameObject);
        }
    }

    public class SpeedBoostAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            EffectApplier ea = owner.GetComponent<EffectApplier>();
            if (ea != null) ea.ApplyEffect(AbilityEffect.SpeedBoosted, duration, ownerId);
        }
    }

    public class CloneAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            GameObject clone = Instantiate(owner, owner.transform.position, owner.transform.rotation);
            clone.name = "Clone";
            Destroy(clone, duration);

            CloneComponent cc = clone.AddComponent<CloneComponent>();
            cc.ownerId = ownerId;
            cc.lifetime = duration;
        }
    }

    public class CloneComponent : MonoBehaviour
    {
        public int ownerId;
        public float lifetime;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= lifetime) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                IDamageable dmg = other.GetComponent<IDamageable>();
                if (dmg != null) dmg.TakeDamage(5f, ownerId);
            }
        }
    }

    public class ShieldAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            EffectApplier ea = owner.GetComponent<EffectApplier>();
            if (ea != null) ea.ApplyEffect(AbilityEffect.Shielded, duration, ownerId);
        }
    }

    public class TeleportAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            owner.transform.position = targetPosition;
        }
    }

    public class TornadoAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            GameObject tornado = new GameObject("Tornado");
            tornado.transform.position = targetPosition;

            TornadoComponent tc = tornado.AddComponent<TornadoComponent>();
            tc.ownerId = ownerId;
            tc.damage = damage;
            tc.duration = duration;
            tc.range = range;

            Destroy(tornado, duration + 1f);
        }
    }

    public class TornadoComponent : MonoBehaviour
    {
        public int ownerId;
        public float damage;
        public float duration;
        public float range;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer > 0.5f)
            {
                timer = 0;
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Player"))
                    {
                        IDamageable dmg = hit.GetComponent<IDamageable>();
                        if (dmg != null) dmg.TakeDamage(damage, ownerId);

                        Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            Vector2 pullDir = (transform.position - hit.transform.position).normalized;
                            rb.AddForce(pullDir * 5f, ForceMode2D.Impulse);
                        }
                    }
                }
            }
        }
    }

    public class EMPBlastAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(owner.transform.position, range);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    EffectApplier ea = hit.GetComponent<EffectApplier>();
                    if (ea != null) ea.ApplyEffect(AbilityEffect.Stunned, 1.5f, ownerId);
                }
            }
        }
    }

    public class RocketPunchAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Rigidbody2D rb = owner.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.AddForce(direction.normalized * 20f, ForceMode2D.Impulse);
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll((Vector2)owner.transform.position + direction.normalized * 2f, 1.5f);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    IDamageable dmg = hit.GetComponent<IDamageable>();
                    if (dmg != null) dmg.TakeDamage(damage, ownerId);
                }
            }
        }
    }

    public class LaserAttackAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            RaycastHit2D hit = Physics2D.Raycast(owner.transform.position, direction, range);
            if (hit.collider != null)
            {
                IDamageable dmg = hit.collider.GetComponent<IDamageable>();
                if (dmg != null) dmg.TakeDamage(damage, ownerId);
            }
        }
    }

    public class GravityFlipAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            EffectApplier ea = owner.GetComponent<EffectApplier>();
            if (ea != null) ea.ApplyEffect(AbilityEffect.GravityFlipped, duration, ownerId);
        }
    }

    public class TimeSlowAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Time.timeScale = 0.3f;
            Time.fixedDeltaTime = 0.02f * 0.3f;
            Invoke(nameof(ResetTime), duration);
        }

        private void ResetTime()
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }
    }

    public class DroneStrikeAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Invoke(nameof(ExecuteStrike), 1f);

            void ExecuteStrike()
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(targetPosition, 2f);
                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Player"))
                    {
                        IDamageable dmg = hit.GetComponent<IDamageable>();
                        if (dmg != null) dmg.TakeDamage(damage, ownerId);
                    }
                }
            }
        }
    }

    public class ShockwaveAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(owner.transform.position, range);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    IDamageable dmg = hit.GetComponent<IDamageable>();
                    if (dmg != null) dmg.TakeDamage(damage, ownerId);

                    Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector2 pushDir = (hit.transform.position - owner.transform.position).normalized;
                        rb.AddForce(pushDir * 10f, ForceMode2D.Impulse);
                    }
                }
            }
        }
    }

    public class TrapMineAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            GameObject mine = new GameObject("TrapMine");
            mine.transform.position = owner.transform.position;

            CircleCollider2D col = mine.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            col.isTrigger = true;

            MineComponent mc = mine.AddComponent<MineComponent>();
            mc.ownerId = ownerId;
            mc.damage = damage;

            Destroy(mine, 15f);
        }
    }

    public class MineComponent : MonoBehaviour
    {
        public int ownerId;
        public float damage;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                IDamageable dmg = other.GetComponent<IDamageable>();
                if (dmg != null) dmg.TakeDamage(damage, ownerId);

                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2f);
                foreach (var hit in hits)
                {
                    Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.AddForce((hit.transform.position - transform.position).normalized * 8f, ForceMode2D.Impulse);
                }

                Destroy(gameObject);
            }
        }
    }

    public class StickyGlueAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            RaycastHit2D hit = Physics2D.Raycast(owner.transform.position, direction, range);
            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                EffectApplier ea = hit.collider.GetComponent<EffectApplier>();
                if (ea != null) ea.ApplyEffect(AbilityEffect.Slowed, duration, ownerId);
            }
        }
    }

    public class PoisonCloudAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            GameObject cloud = new GameObject("PoisonCloud");
            cloud.transform.position = targetPosition;

            PoisonCloudComponent pc = cloud.AddComponent<PoisonCloudComponent>();
            pc.ownerId = ownerId;
            pc.damage = damage;
            pc.duration = duration;
            pc.range = range;

            Destroy(cloud, duration + 1f);
        }
    }

    public class PoisonCloudComponent : MonoBehaviour
    {
        public int ownerId;
        public float damage;
        public float duration;
        public float range;
        private float tickTimer;

        private void Update()
        {
            tickTimer += Time.deltaTime;
            if (tickTimer > 0.5f)
            {
                tickTimer = 0;
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Player"))
                    {
                        IDamageable dmg = hit.GetComponent<IDamageable>();
                        if (dmg != null) dmg.TakeDamage(damage * 0.3f, ownerId);

                        EffectApplier ea = hit.GetComponent<EffectApplier>();
                        if (ea != null) ea.ApplyEffect(AbilityEffect.Poisoned, 2f, ownerId);
                    }
                }
            }
        }
    }

    public class ThunderStrikeAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(targetPosition, 1.5f);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    IDamageable dmg = hit.GetComponent<IDamageable>();
                    if (dmg != null) dmg.TakeDamage(damage, ownerId);

                    EffectApplier ea = hit.GetComponent<EffectApplier>();
                    if (ea != null) ea.ApplyEffect(AbilityEffect.Stunned, 0.5f, ownerId);
                }
            }
        }
    }

    public class SuperJumpAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Rigidbody2D rb = owner.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(rb.velocity.x, 25f);
            }
        }
    }

    public class DashSlashAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Vector2 dashEnd = (Vector2)owner.transform.position + direction.normalized * range;
            owner.transform.position = dashEnd;

            Collider2D[] hits = Physics2D.OverlapCircleAll(dashEnd, 1.5f);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    IDamageable dmg = hit.GetComponent<IDamageable>();
                    if (dmg != null) dmg.TakeDamage(damage, ownerId);
                }
            }
        }
    }

    public class SmokeBombAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            EffectApplier ea = owner.GetComponent<EffectApplier>();
            if (ea != null) ea.ApplyEffect(AbilityEffect.Invisible, duration, ownerId);
        }
    }

    public class RageModeAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            PlayerStats stats = owner.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.damageMultiplier = 2f;
                stats.moveSpeedMultiplier = 1.3f;
                Invoke(nameof(ResetRage), duration);
            }
        }

        private void ResetRage()
        {
            PlayerStats stats = owner.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.damageMultiplier = 1f;
                stats.moveSpeedMultiplier = 1f;
            }
        }
    }

    public class MagneticPullAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(owner.transform.position, range);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector2 pullDir = (owner.transform.position - hit.transform.position).normalized;
                        rb.AddForce(pullDir * 15f, ForceMode2D.Impulse);
                    }
                }
            }
        }
    }

    public class IceWallAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            Vector2 wallPos = (Vector2)owner.transform.position + direction.normalized * 3f;
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = wallPos;
            wall.transform.localScale = new Vector3(0.5f, 4f, 1f);

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.5f, 4f);

            IceWallComponent iwc = wall.AddComponent<IceWallComponent>();
            iwc.lifetime = duration;

            Destroy(wall, duration);
        }
    }

    public class IceWallComponent : MonoBehaviour
    {
        public float lifetime;
        private float timer;

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer > lifetime) Destroy(gameObject);
        }
    }

    public class HomingMissileAbility : AbilityBase
    {
        protected override void ExecuteAbility(Vector2 direction, Vector2 targetPosition)
        {
            GameObject missile = new GameObject("HomingMissile");
            missile.transform.position = owner.transform.position;

            Rigidbody2D rb = missile.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;

            HomingMissileComponent hm = missile.AddComponent<HomingMissileComponent>();
            hm.ownerId = ownerId;
            hm.damage = damage;
            hm.speed = 15f;
            hm.range = range;
            hm.rb = rb;

            Destroy(missile, 5f);
        }
    }

    public class HomingMissileComponent : MonoBehaviour
    {
        public int ownerId;
        public float damage;
        public float speed;
        public float range;
        public Rigidbody2D rb;
        private Vector2 spawnPos;
        private GameObject target;

        private void Start()
        {
            spawnPos = transform.position;
            FindTarget();
        }

        private void FindTarget()
        {
            float closestDist = float.MaxValue;
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    float dist = Vector2.Distance(transform.position, hit.transform.position);
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        target = hit.gameObject;
                    }
                }
            }
        }

        private void Update()
        {
            if (target != null && target.activeSelf)
            {
                Vector2 dir = (target.transform.position - transform.position).normalized;
                rb.velocity = dir * speed;
            }

            if (Vector2.Distance(spawnPos, transform.position) > range)
            {
                Explode();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                IDamageable dmg = other.GetComponent<IDamageable>();
                if (dmg != null) dmg.TakeDamage(damage, ownerId);
            }
            Explode();
        }

        private void Explode()
        {
            Destroy(gameObject);
        }
    }
}
