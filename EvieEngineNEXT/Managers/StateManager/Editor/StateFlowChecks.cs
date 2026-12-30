using System;

namespace EvieEngineNEXT.Managers.Editor
{
    internal static class StateFlowChecks
    {
#if UNITY_EDITOR
        [UnityEditor.MenuItem("Tools/EENEXT/Check StateManager")]
        private static void Check()
        {
            Run();
            UnityEngine.Debug.Log("StateManager checks passed.");
        }
#endif
        internal static void Run()
        {
            var game = new GameStateFlow(GameState.MainMenu);
            Require(!game.TryPause() && !game.TryPop(GameState.MainMenu));
            Require(game.TryPush(GameState.Settings) && game.TryPop(GameState.Settings));
            Require(game.TrySet(GameState.Loading) && !game.TryPush(GameState.Inventory));
            Require(game.TrySet(GameState.Gameplay) && game.AllowsPlayerControl);
            Require(game.TryPush(GameState.Dialogue) && !game.AllowsPlayerControl);
            Require(game.TryPause() && !game.TryPause());
            Require(game.TryPush(GameState.Settings) && game.IsPaused && !game.TryResume());
            Require(game.TryPop(GameState.Settings) && game.TryResume());
            Require(game.Is(GameState.Dialogue) && game.Previous == GameState.Paused);
            Require(game.TryPause() && game.TrySet(GameState.GameOver));
            Require(!game.IsPaused && game.Stack.Count == 1 && !game.TryResume());

            Predicate<StateChange> veto = change => change.To != GameState.Gameplay;
            game.Guard += veto;
            game.Guard += change => true;
            Require(!game.Can(StateAction.Set, GameState.Gameplay) && !game.TrySet(GameState.Gameplay));
            game.Guard -= veto;
            int count = 0;
            game.Changed += change =>
            {
                Require(change.From == GameState.GameOver && change.Reason == "retry");
                Require(game.Is(change.To) && !game.TryPause());
                count++;
            };
            Require(game.Can(StateAction.Set, GameState.Gameplay) && count == 0);
            Require(game.TrySet(GameState.Gameplay, "retry") && count == 1);
        }

        private static void Require(bool condition, [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
        {
            if (!condition) throw new InvalidOperationException("StateManager check failed at line " + line);
        }
    }
}
