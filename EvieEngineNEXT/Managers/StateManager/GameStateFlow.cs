using System;
using System.Collections.Generic;

namespace EvieEngineNEXT.Managers
{
    // Stable values for serialized references. Modes replace the entire stack.
    public enum GameState
    {
        Boot = 0, MainMenu = 1, Loading = 2, Gameplay = 3, GameOver = 4, Victory = 5,
        Dialogue = 10, Cutscene = 11, Inventory = 12, Paused = 13, Settings = 14
    }

    public enum StateAction { Set, Push, Pop }

    public readonly struct StateChange
    {
        public readonly GameState From, To;
        public readonly StateAction Action;
        public readonly string Reason;

        public StateChange(GameState from, GameState to, StateAction action, string reason)
        {
            From = from;
            To = to;
            Action = action;
            Reason = reason;
        }
    }

    public sealed class GameStateFlow
    {
        private readonly List<GameState> stack = new List<GameState>(5);
        private bool busy;

        public IReadOnlyList<GameState> Stack { get; }
        public GameState Current => stack[stack.Count - 1];
        public GameState BaseState => stack[0];
        public GameState? Previous { get; private set; }
        public bool IsPaused => Contains(GameState.Paused);
        public bool AllowsPlayerControl => Current == GameState.Gameplay;
        public event Predicate<StateChange> Guard;
        public event Action<StateChange> Changed;

        public GameStateFlow(GameState initial = GameState.Gameplay)
        {
            if (!IsMode(initial)) throw new ArgumentOutOfRangeException(nameof(initial));
            stack.Add(initial);
            Stack = stack.AsReadOnly();
        }

        public static bool IsMode(GameState state) =>
            state >= GameState.Boot && state <= GameState.Victory;

        public bool Is(GameState state) => Current == state;
        public bool Contains(GameState state) => stack.Contains(state);

        public bool TrySet(GameState mode, string reason = null) =>
            Run(StateAction.Set, mode, reason, true);

        public bool TryPush(GameState overlay, string reason = null) =>
            Run(StateAction.Push, overlay, reason, true);

        // Require ownership of the top layer so stale UI cannot close a different screen.
        public bool TryPop(GameState expected, string reason = null) =>
            Current == expected && Run(StateAction.Pop, expected, reason, true);

        public bool TryPause(string reason = null) => TryPush(GameState.Paused, reason);
        public bool TryResume(string reason = null) => TryPop(GameState.Paused, reason);

        // For Pop, state is the expected top. Guards should be side-effect free.
        public bool Can(StateAction action, GameState state, string reason = null) =>
            Run(action, state, reason, false);

        private bool CanPush(GameState state)
        {
            if (Contains(state)) return false;
            switch (state)
            {
                case GameState.Settings:
                    return Current == GameState.MainMenu || Current == GameState.Paused;
                case GameState.Paused:
                    return BaseState == GameState.Gameplay;
                case GameState.Dialogue:
                case GameState.Inventory:
                case GameState.Cutscene:
                    return Current == GameState.Gameplay;
                default:
                    return false;
            }
        }

        private bool Run(StateAction action, GameState state, string reason, bool commit)
        {
            if (busy) return false;
            switch (action)
            {
                case StateAction.Set:
                    if (!IsMode(state) || Current == state) return false;
                    break;
                case StateAction.Push:
                    if (!CanPush(state)) return false;
                    break;
                case StateAction.Pop:
                    if (stack.Count == 1 || Current != state) return false;
                    state = stack[stack.Count - 2];
                    break;
                default:
                    return false;
            }

            var change = new StateChange(Current, state, action, reason);
            busy = true;
            try
            {
                var guards = Guard;
                if (guards != null)
                    foreach (Predicate<StateChange> guard in guards.GetInvocationList())
                        if (!guard(change)) return false;

                if (!commit) return true;
                Previous = Current;
                if (action == StateAction.Set) stack.Clear();
                if (action == StateAction.Pop) stack.RemoveAt(stack.Count - 1);
                else stack.Add(state);

                Changed?.Invoke(change);
                return true;
            }
            finally { busy = false; }
        }
    }
}
