using System;
using System.Collections.Generic;
using UnityEngine;
using EvieEngineNEXT.GameSystems.ItemsCore;

namespace EvieShooterCore
{
    // Features are shared definitions. Mutable data belongs to a StackEntry.
    [Serializable] public abstract class ItemFeature { }

    // Optional strategies implemented by custom serializable features.
    public interface IShotPattern
    {
        void Shoot(WeaponSystem source, StackEntry weapon, Ray sight);
    }

    public interface IUseAction
    {
        bool Use(ShooterStats user, StackEntry entry);
    }

    [Serializable]
    public sealed class WeaponSpec : ItemFeature
    {
        public string ammoId;
        [Min(1)] public int magazine = 30, pellets = 1;
        public bool automatic = true, melee;
        [Min(.01f)] public float interval = .1f, reloadSeconds = 1.6f, range = 100;
        public Vector2 damage = new(18, 22);
        [Range(0, 30)] public float spread = .6f;
        [Min(0)] public float recoil = .7f, staminaCost;
        [Range(20, 85)] public float aimFov = 52;
        public GameObject viewPrefab;
        public AudioClip shotSound;
    }

    [Serializable]
    public struct Modifier
    {
        public string stat;
        public float flat, percent;
    }

    [Serializable]
    public sealed class Equipment : ItemFeature
    {
        public string slot = "charm";
        public Modifier[] modifiers = Array.Empty<Modifier>();
    }

    [Serializable]
    public sealed class Consumable : ItemFeature
    {
        public float healing, stamina;
        [Min(0)] public float duration;
        public Modifier[] modifiers = Array.Empty<Modifier>();
    }

    [CreateAssetMenu(menuName = "Evie Shooter/Item")]
    public sealed class ShooterItem : GameItem
    {
        [Min(0)] public float weight;
        public string englishName, englishDescription;
        [Min(0)] public int price;
        public bool allowSell = true, allowDrop = true;
        [Min(1)] public int roundsPerUnit = 1;
        [Min(1)] public int stackLimit = 1;
        [SerializeReference] public List<ItemFeature> features = new();

        public T Get<T>() where T : class
        {
            foreach (var feature in features)
                if (feature is T typed) return typed;
            return null;
        }

        public int Capacity => Get<WeaponSpec>() != null || Get<Equipment>() != null
            ? 1 : Mathf.Max(1, stackLimit);
    }
}
