using UnityEditor;
using UnityEngine;

namespace EvieEngineNEXT.Managers.Editor
{
    [CustomEditor(typeof(StateManager))]
    public sealed class StateManagerEditor : UnityEditor.Editor
    {
        private GameState targetState = GameState.Paused;

        public override bool RequiresConstantRepaint() => Application.isPlaying;

        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(Application.isPlaying))
                DrawDefaultInspector();

            var flow = ((StateManager)target).Flow;
            if (!Application.isPlaying || flow == null) return;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Current", flow.Current.ToString());
            EditorGUILayout.LabelField("Previous", flow.Previous?.ToString() ?? "-");
            EditorGUILayout.HelpBox(string.Join(" > ", flow.Stack), MessageType.Info);
            EditorGUILayout.Toggle("Paused", flow.IsPaused);
            EditorGUILayout.Toggle("Player control allowed", flow.AllowsPlayerControl);
            targetState = (GameState)EditorGUILayout.EnumPopup("Target", targetState);
            bool mode = GameStateFlow.IsMode(targetState);
            if (GUILayout.Button(mode ? "Set mode (clear stack)" : "Push overlay"))
                Report(mode ? flow.TrySet(targetState, "Inspector") : flow.TryPush(targetState, "Inspector"));
            using (new EditorGUI.DisabledScope(flow.Stack.Count == 1))
                if (GUILayout.Button("Pop " + flow.Current))
                    Report(flow.TryPop(flow.Current, "Inspector"));
        }

        private static void Report(bool accepted)
        {
            if (!accepted) Debug.LogWarning("State transition rejected.");
        }
    }
}
