using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

namespace EvieShooterCore
{
    public sealed class StackEntry
    {
        public ShooterItem Item { get; }
        public int Count { get; internal set; }
        public int Loaded { get; internal set; }
        public string Slot { get; internal set; }
        public Dictionary<string, string> Data { get; } = new();
        public WeaponSpec Weapon => Item.Get<WeaponSpec>();

        internal StackEntry(ShooterItem item, int count)
        {
            Item = item;
            Count = count;
        }
    }

    public sealed class Loadout
    {
        private readonly List<StackEntry> items = new();
        private readonly Dictionary<string, ShooterItem> catalog = new(StringComparer.Ordinal);
        public IReadOnlyList<StackEntry> Items { get; }
        public int Capacity { get; }
        public event Action Changed;
        public float Weight
        {
            get
            {
                float sum = 0;
                foreach (var e in items)
                {
                    sum += e.Count * e.Item.weight;
                    if (e.Loaded > 0)
                    {
                        var ammo = catalog[e.Weapon.ammoId];
                        sum += e.Loaded * ammo.weight / Math.Max(1, ammo.roundsPerUnit);
                    }
                }
                return sum;
            }
        }

        public Loadout(IEnumerable<ShooterItem> definitions, int capacity = 24)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
            Items = items.AsReadOnly();
            foreach (var item in definitions)
            {
                if (!item || string.IsNullOrWhiteSpace(item.id) || catalog.ContainsKey(item.id))
                    throw new ArgumentException("Missing or duplicate item ID: " + item?.id);
                catalog.Add(item.id, item);
            }
            foreach (var item in catalog.Values)
            {
                var w = item.Get<WeaponSpec>();
                if (w != null && ((!w.melee && (string.IsNullOrEmpty(w.ammoId) ||
                    !catalog.TryGetValue(w.ammoId, out var ammo) || ammo.Get<WeaponSpec>() != null ||
                    ammo.Get<Equipment>() != null || ammo.roundsPerUnit < 1 || ammo.roundsPerUnit > w.magazine)) || w.magazine < 1 || w.pellets < 1 || w.interval <= 0 ||
                    w.reloadSeconds <= 0 || w.range <= 0))
                    throw new ArgumentException("Invalid weapon or ammo reference: " + item.id);
            }
        }

        public bool Owns(StackEntry entry) => items.Contains(entry);

        public Loadout EmptyCopy(int capacity = 64) => new Loadout(catalog.Values, capacity);

        // Retain magazines and instance metadata when items change owners.
        public bool Transfer(StackEntry entry, int amount, Loadout destination)
        {
            if (destination == null || destination == this || !Owns(entry) || amount < 1 ||
                amount > entry.Count || !destination.catalog.TryGetValue(entry.Item.id, out var item) ||
                item != entry.Item || destination.Count(item.id) > int.MaxValue - amount) return false;
            StackEntry merge = null;
            if (entry.Data.Count == 0 && item.Capacity > 1)
                merge = destination.items.Find(x => x.Item == item && x.Data.Count == 0 &&
                    x.Count <= item.Capacity - amount);
            if (merge == null)
            {
                if (destination.items.Count >= destination.Capacity) return false;
                var copy = new StackEntry(item, amount) { Loaded = entry.Loaded };
                foreach (var kv in entry.Data) copy.Data[kv.Key] = kv.Value;
                destination.items.Add(copy);
            }
            else merge.Count += amount;
            entry.Count -= amount;
            if (entry.Count == 0) { items.Remove(entry); entry.Slot = null; }
            destination.Changed?.Invoke();
            Changed?.Invoke();
            return true;
        }

        public StackEntry Equipped(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return null;
            foreach (var e in items) if (e.Slot == slot) return e;
            return null;
        }
        public int Count(string id)
        {
            int amount = 0;
            foreach (var e in items) if (e.Item.id == id) amount += e.Count;
            return amount;
        }

        public bool Add(string id, int count = 1)
        {
            if (id == null || !catalog.TryGetValue(id, out var item) || count < 1 ||
                Count(id) > int.MaxValue - count) return false;
            int limit = item.Capacity;
            long free = (long)(Capacity - items.Count) * limit;
            foreach (var e in items) if (e.Item == item) free += limit - e.Count;
            if (free < count) return false;
            foreach (var e in items)
            {
                if (e.Item != item) continue;
                int take = Math.Min(limit - e.Count, count);
                e.Count += take;
                count -= take;
            }
            while (count > 0)
            {
                int take = Math.Min(limit, count);
                items.Add(new StackEntry(item, take));
                count -= take;
            }
            Changed?.Invoke();
            return true;
        }

        private static bool Fits(StackEntry e, string slot)
        {
            if (e.Weapon != null) return slot == "primary" || slot == "secondary";
            if (e.Item.Get<Equipment>()?.slot == "artefact")
                return slot is "artefact" or "artefact2" or "artefact3" or "artefact4";
            return !string.IsNullOrWhiteSpace(slot) && slot != "primary" && slot != "secondary"
                && e.Item.Get<Equipment>()?.slot == slot;
        }

        public bool Equip(StackEntry entry, string slot)
        {
            if (!items.Contains(entry) || (slot != null && !Fits(entry, slot))) return false;
            var old = slot == null ? null : Equipped(slot);
            if (old != null) old.Slot = null;
            entry.Slot = slot;
            Changed?.Invoke();
            return true;
        }

        public bool Remove(StackEntry entry, int amount = 1)
        {
            if (!items.Contains(entry) || amount <= 0 || entry.Count < amount) return false;
            entry.Count -= amount;
            if (entry.Count == 0) { items.Remove(entry); entry.Slot = null; }
            Changed?.Invoke();
            return true;
        }

        public int Reload(StackEntry gun)
        {
            if (!items.Contains(gun) || gun.Weapon == null || gun.Weapon.melee) return 0;
            int before = gun.Loaded;
            for (int i = items.Count - 1; i >= 0 && gun.Loaded < gun.Weapon.magazine; --i)
            {
                var ammo = items[i];
                if (ammo.Item.id != gun.Weapon.ammoId) continue;
                int pack = Math.Max(1, ammo.Item.roundsPerUnit);
                int take = Math.Min((gun.Weapon.magazine - gun.Loaded) / pack, ammo.Count);
                gun.Loaded += take * pack;
                ammo.Count -= take;
                if (ammo.Count == 0) items.RemoveAt(i);
            }
            if (gun.Loaded != before) Changed?.Invoke();
            return gun.Loaded - before;
        }

        public bool SpendRound(StackEntry gun)
        {
            if (gun == null || gun.Loaded < 1 || !items.Contains(gun)) return false;
            gun.Loaded--;
            Changed?.Invoke();
            return true;
        }

        private sealed class Row
        {
            public string id, slot;
            public int count, loaded;
            public Dictionary<string, string> data;
        }

        public string Export()
        {
            return JsonConvert.SerializeObject(items.ConvertAll(e => new Row
            {
                id = e.Item.id, count = e.Count, loaded = e.Loaded, slot = e.Slot, data = e.Data
            }));
        }

        public bool Restore(string json)
        {
            if (string.IsNullOrEmpty(json)) return false;
            var next = new List<StackEntry>();
            var used = new HashSet<string>();
            var counts = new Dictionary<string, long>();
            try
            {
                var rows = JsonConvert.DeserializeObject<List<Row>>(json);
                if (rows == null || rows.Count > Capacity) return false;
                foreach (var row in rows)
                {
                    if (row?.id == null || !catalog.TryGetValue(row.id, out var def) ||
                        row.count < 1 || row.count > def.Capacity ||
                        row.loaded < 0 || row.loaded > (def.Get<WeaponSpec>() is WeaponSpec w && !w.melee ? w.magazine : 0)) return false;
                    counts.TryGetValue(row.id, out long total);
                    if ((counts[row.id] = total + row.count) > int.MaxValue) return false;
                    var entry = new StackEntry(def, row.count) { Loaded = row.loaded, Slot = row.slot };
                    if (row.slot != null && (!Fits(entry, row.slot) || !used.Add(row.slot))) return false;
                    if (row.data != null) foreach (var kv in row.data) entry.Data[kv.Key] = kv.Value;
                    next.Add(entry);
                }
            }
            catch (JsonException) { return false; }
            items.Clear();
            items.AddRange(next);
            Changed?.Invoke();
            return true;
        }
    }
}
