using System;
using UnityEngine;
using EvieEngineNEXT.Managers;
using Random = UnityEngine.Random;

namespace EvieShooterCore
{
    // Commands are independent of keyboard bindings. Reload commits only on completion.
    public sealed class WeaponSystem : MonoBehaviour
    {
        public ShooterStats stats;
        public Camera sight;
        public LayerMask hitMask = Physics.DefaultRaycastLayers;
        public StackEntry Current { get; private set; }
        public string ActiveSlot { get; private set; } = "primary";
        public bool Aiming { get; private set; }
        public bool Reloading => pending != null;
        public float ReloadProgress => Reloading ? Mathf.Clamp01(1 - (finish - Time.time) /
            pending.Weapon.reloadSeconds) : 0;
        public float DrawProgress => Mathf.Clamp01((Time.time - drawn) / .32f);
        public event Action<StackEntry> Switched;
        public event Action<WeaponSpec> Fired;
        public event Action<Vector3, bool> Impact;
        private StackEntry pending;
        private float finish, nextFire, drawn;
        private Loadout bag;
        private bool Ready => isActiveAndEnabled && Current != null && stats.Health > 0 &&
            StateManager.Game.AllowsPlayerControl && Time.timeScale > 0;

        public void Bind(ShooterStats owner, Camera camera)
        {
            if (bag != null) bag.Changed -= Sync;
            stats = owner;
            sight = camera;
            bag = stats.Bag;
            bag.Changed += Sync;
            Sync();
        }

        private void OnDestroy()
        {
            if (bag != null) bag.Changed -= Sync;
        }

        private void OnDisable() => Cancel();

        private void Sync()
        {
            var entry = bag.Equipped(ActiveSlot);
            if (entry == Current) return;
            Cancel();
            Current = entry;
            drawn = Time.time;
            Switched?.Invoke(entry);
        }

        public void Select(bool secondary)
        {
            ActiveSlot = secondary ? "secondary" : "primary";
            Sync();
        }

        public void Cancel()
        {
            pending = null;
            Aiming = false;
        }

        public void Aim(bool held) => Aiming = held && Ready && !Current.Weapon.melee && !Reloading && DrawProgress >= 1;

        public bool Reload()
        {
            if (!Ready || Reloading || DrawProgress < 1 || Current.Weapon.melee || Current.Loaded >= Current.Weapon.magazine ||
                bag.Count(Current.Weapon.ammoId) == 0) return false;
            Aiming = false;
            pending = Current;
            finish = Time.time + pending.Weapon.reloadSeconds;
            return true;
        }

        private void Update()
        {
            if (!Ready)
            {
                if (!StateManager.Game.IsPaused) Cancel();
                return;
            }
            if (Reloading && Time.time >= finish)
            {
                var gun = pending;
                pending = null;
                bag.Reload(gun);
            }
        }

        public bool Fire(bool pressed)
        {
            if (!Ready || DrawProgress < 1 || Reloading || Time.time < nextFire || !sight) return false;
            var gun = Current;
            var spec = gun.Weapon;
            if ((!pressed && !spec.automatic) || (!spec.melee && Current.Loaded < 1) || !stats.Spend(spec.staminaCost)) return false;
            nextFire = Time.time + spec.interval;
            if (!spec.melee) bag.SpendRound(gun);
            var origin = sight.transform;
            if (gun.Item.Get<IShotPattern>() is IShotPattern pattern)
                pattern.Shoot(this, gun, new Ray(origin.position, origin.forward));
            else
                Hitscan(spec, origin);
            Fired?.Invoke(spec);
            return true;
        }

        private void Hitscan(WeaponSpec spec, Transform origin)
        {
            float radius = Mathf.Tan(spec.spread * Mathf.Deg2Rad) * (Aiming ? .4f : 1);
            for (int i = 0; i < spec.pellets; i++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                var dir = origin.TransformDirection(new Vector3(offset.x, offset.y, 1)).normalized;
                if (!Physics.Raycast(origin.position, dir, out var hit, spec.range, hitMask,
                    QueryTriggerInteraction.Ignore)) continue;
                var receiver = hit.collider.GetComponentInParent<IDamageable>();
                if (receiver != null && !ReferenceEquals(receiver, stats))
                    receiver.TakeDamage(stats.Value("Damage", Random.Range(spec.damage.x, spec.damage.y)));
                Impact?.Invoke(hit.point, receiver != null);
            }
        }
    }
}
