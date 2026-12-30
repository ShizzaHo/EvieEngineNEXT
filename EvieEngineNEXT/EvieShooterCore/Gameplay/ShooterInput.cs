using EvieEngineNEXT.Managers;
using UnityEngine;

namespace EvieShooterCore
{
    [DefaultExecutionOrder(-50)]
    public sealed class ShooterInput : MonoBehaviour
    {
        public WeaponSystem weapons;
        public ShooterMotor motor;
        public FPCCamera look;
        public bool menus = true;
        public Inventory.InventoryHost inventory;
        public bool CanAct => StateManager.Game.AllowsPlayerControl && motor.Stats.Health > 0;
        public ShooterPickup Nearby { get; private set; }
        private bool? locked;

        private void Update()
        {
            var flow = StateManager.Game;
            if (flow.Is(GameState.Inventory) && inventory)
            {
                if (Input.GetKeyDown(KeyCode.Escape) && inventory.Back()) return;
                if (inventory.Editing && !Input.GetKeyDown(KeyCode.Tab)) return;
            }
            if (menus && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
            {
                if (flow.Is(GameState.Inventory)) flow.TryPop(GameState.Inventory);
                else if (flow.Is(GameState.Paused)) flow.TryResume();
                else if (CanAct) flow.TryPause();
            }
            if (menus && (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.I)))
            {
                if (flow.Is(GameState.Inventory)) flow.TryPop(GameState.Inventory);
                else if (CanAct) flow.TryPush(GameState.Inventory);
            }

            bool active = CanAct;
            if (locked != active || (active && Input.GetMouseButtonDown(0) && !look.HasControl))
            {
                locked = active;
                if (active) look.EnableLook(); else look.DisableLook();
                Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !active;
            }
            Nearby = null;
            if (!active || !look.HasControl)
            {
                motor.Aiming = false;
                weapons.Aim(false);
                return;
            }
            if (Input.GetKeyDown(KeyCode.Alpha1)) weapons.Select(false);
            if (Input.GetKeyDown(KeyCode.Alpha2)) weapons.Select(true);
            if (Input.mouseScrollDelta.y != 0) weapons.Select(weapons.ActiveSlot == "primary");
            if (Input.GetKeyDown(KeyCode.R)) weapons.Reload();
            weapons.Aim(Input.GetMouseButton(1));
            motor.Aiming = weapons.Aiming;
            if (Input.GetMouseButton(0)) weapons.Fire(Input.GetMouseButtonDown(0));

            var t = weapons.sight.transform;
            if (Physics.Raycast(t.position, t.forward, out var hit, 3.5f, weapons.hitMask, QueryTriggerInteraction.Ignore))
                Nearby = hit.collider.GetComponentInParent<ShooterPickup>();
            if (Nearby && Input.GetKeyDown(KeyCode.E)) Nearby.Take(motor.Stats.Bag);
        }
    }
}

