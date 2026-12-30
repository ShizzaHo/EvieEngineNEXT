using System;
using System.Collections.Generic;
using EvieEngineNEXT.GameSystems.ItemsCore;
using EvieEngineNEXT.GameSystems.InventoryCore;
using UnityEngine;

namespace EvieShooterCore
{
    // Optional entry point for authored scenes. Demo builds its own rig at runtime.
    [DefaultExecutionOrder(-200), DisallowMultipleComponent, RequireComponent(typeof(ShooterMotor), typeof(WeaponSystem))]
    public sealed class ShooterRig : MonoBehaviour
    {
        public FPCCamera look;
        public Camera sight;
        public Transform viewRoot;
        public AudioSource effects;
        public GameItemsLib library;
        public ShooterItem[] additionalItems = Array.Empty<ShooterItem>();
        [Min(1)] public int capacity = 24;
        [Tooltip("Optional one-time copy of matching quantities. Source stays untouched.")]
        public InventoryCore initialInventory;
        public bool bindDesktopControls = true;
        public Loadout Bag { get; private set; }

        private void Awake()
        {
            if (!look || !sight)
            {
                Debug.LogError("ShooterRig requires FPCCamera and a sight camera.", this);
                enabled = false;
                return;
            }
            var defs = new List<ShooterItem>();
            if (library && library.items != null)
                foreach (var item in library.items)
                    if (item is ShooterItem definition) defs.Add(definition);
            defs.AddRange(additionalItems);
            Bag = new Loadout(defs, capacity);
            if (initialInventory && initialInventory.slots != null)
                foreach (var slot in initialInventory.slots)
                    if (slot != null && slot.count > 0 && !Bag.Add(slot.itemID, slot.count))
                        Debug.LogWarning($"ShooterRig skipped {slot.itemID}: unknown ID or insufficient space.", this);

            var stats = GetComponent<ShooterStats>();
            stats.Initialize(Bag);
            var motor = GetComponent<ShooterMotor>();
            motor.cameraTransform = look.transform;
            look.player = motor;
            look.outputCamera = sight;
            var weapons = GetComponent<WeaponSystem>();
            weapons.Bind(stats, sight);
            var root = viewRoot ? viewRoot : sight.transform;
            if (!root.TryGetComponent<HandsView>(out var hands)) hands = root.gameObject.AddComponent<HandsView>();
            hands.weapons = weapons;
            hands.motor = motor;
            hands.look = look;
            hands.effects = effects;
            if (!TryGetComponent<Inventory.InventoryHost>(out var inventory))
                inventory = gameObject.AddComponent<Inventory.InventoryHost>();
            inventory.Bind(stats,sight);
            if (bindDesktopControls)
            {
                if (!TryGetComponent<ShooterInput>(out var controls)) controls = gameObject.AddComponent<ShooterInput>();
                controls.inventory = inventory;
                controls.motor = motor;
                controls.weapons = weapons;
                controls.look = look;
            }
        }
    }
}


