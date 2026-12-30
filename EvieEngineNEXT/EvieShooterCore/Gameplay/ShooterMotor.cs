using EvieEngineNEXT.Managers;
using UnityEngine;

namespace EvieShooterCore
{
    [RequireComponent(typeof(ShooterStats))]
    public sealed class ShooterMotor : DynamicFPCController
    {
        public ShooterStats Stats { get; private set; }
        public bool Aiming { get; set; }
        private bool exhausted;
        private float baseJump;
        protected override void Awake()
        {
            base.Awake();
            Stats = GetComponent<ShooterStats>();
            baseJump = jumpForce;
        }

        protected override bool WantsSprint => base.WantsSprint && !Aiming && !exhausted &&
            Stats && Stats.Bag != null && Stats.Encumbrance <= 1;
        protected override bool CanJump => base.CanJump && Stats.Stamina >= 12;
        protected override float MoveSpeed => Stats.Value("WalkSpeed", base.MoveSpeed)
            * (Aiming ? .62f : 1f) * (Stats.Encumbrance > 1 ? .55f : 1f);

        protected override void ReadInput()
        {
            if (Stats.Health <= 0 || !StateManager.Game.AllowsPlayerControl)
            {
                ClearInput();
                return;
            }
            base.ReadInput();
        }

        protected override void Update()
        {
            base.Update();
            if (Stats.Bag == null) return;
            jumpForce = Stats.Value("JumpForce", baseJump);
            if (Stats.Stamina >= 20) exhausted = false;
            if (IsSprinting && !Stats.Spend(12 * (1 + Mathf.Clamp01(Stats.Encumbrance)) * Time.deltaTime))
                exhausted = true;
        }

        protected override void OnJump()
        {
            base.OnJump();
            Stats.Spend(12);
        }
    }
}
