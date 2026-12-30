using System.Collections.Generic;
using UnityEngine;
using EvieEngineNEXT.GameSystems.TriggerZones;

namespace EvieShooterCore
{
    public interface IDamageable { void TakeDamage(float amount); }

    public sealed class ShooterStats : MonoBehaviour, IZoneDamageReceiver, IDamageable
    {
        public Loadout Bag { get; private set; }
        public float Health { get; private set; }
        public float Stamina { get; private set; }
        public float MaxHealth => Mathf.Max(1, Value("MaxHP", 100));
        public float MaxStamina => Mathf.Max(1, Value("MaxStamina", 100));
        public float MaxWeight => Mathf.Max(1, Value("MaxWeight", 25));
        public float Encumbrance => Bag.Weight / MaxWeight;
        public event System.Action Died;
        private readonly Dictionary<ShooterItem, float> buffs = new();
        private readonly List<ShooterItem> expired = new();
        private float recovery;

        public void Initialize(Loadout bag)
        {
            Bag = bag;
            Refill();
        }

        public void Refill()
        {
            buffs.Clear();
            Health = MaxHealth;
            Stamina = MaxStamina;
        }

        public float Value(string stat, float basis)
        {
            float flat = 0, percent = 0;
            void Apply(Modifier[] list)
            {
                if (list == null) return;
                foreach (var m in list)
                    if (m.stat == stat) { flat += m.flat; percent += m.percent; }
            }
            if (Bag != null)
                for (int i = 0; i < Bag.Items.Count; i++)
                {
                    var entry = Bag.Items[i];
                    if (entry.Slot != null) Apply(entry.Item.Get<Equipment>()?.modifiers);
                }
            foreach (var b in buffs) Apply(b.Key.Get<Consumable>().modifiers);
            return (basis + flat) * Mathf.Max(0, 1 + percent * .01f);
        }

        public bool Use(StackEntry entry)
        {
            if (entry == null || Health <= 0 || !Bag.Owns(entry)) return false;
            if (entry.Item.Get<IUseAction>() is IUseAction action) return action.Use(this, entry);
            var c = entry?.Item.Get<Consumable>();
            if (c == null || Health <= 0 || !Bag.Remove(entry)) return false;
            if (c.duration > 0) buffs[entry.Item] = Time.time + c.duration;
            Health = Mathf.Clamp(Health + c.healing, 0, MaxHealth);
            Stamina = Mathf.Clamp(Stamina + c.stamina, 0, MaxStamina);
            return true;
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0 || Health <= 0) return;
            Health = Mathf.Max(0, Health - amount);
            if (Health == 0) Died?.Invoke();
        }

        public bool Spend(float amount)
        {
            if (amount <= 0) return true;
            if (Stamina < amount) return false;
            Stamina -= amount;
            recovery = Time.time + .7f;
            return true;
        }

        private void Update()
        {
            if (Bag == null || Health <= 0) return;
            expired.Clear();
            foreach (var b in buffs) if (b.Value <= Time.time) expired.Add(b.Key);
            foreach (var item in expired) buffs.Remove(item);
            Health = Mathf.Min(MaxHealth, Health + Mathf.Max(0, Value("HPRegeneration", 0)) * Time.deltaTime);
            float gain = Time.time >= recovery ? Value("StaminaRegeneration", 18) * Time.deltaTime : 0;
            Stamina = Mathf.Clamp(Stamina + gain, 0, MaxStamina);
        }
    }
}
