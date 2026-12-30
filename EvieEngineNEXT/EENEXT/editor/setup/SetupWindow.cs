using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace EvieEngineNEXT.Editor
{
    public class SetupWindow : EditorWindow
    {
        private const string RootFolder = "Assets/_ProjectResources";
        private static readonly string[] Folders = { "Models", "Other", "Resources", "Scenes", "Textures", "UI" };

        [SerializeField] private VisualTreeAsset m_VisualTreeAsset = default;

        [MenuItem("Evie Engine NEXT/Другое/Окно установки")]
        public static void ShowExample()
        {
            var window = GetWindow<SetupWindow>();
            window.titleContent = new GUIContent("Evie Engine NEXT");
            window.minSize = new Vector2(360, 310);
        }

        public void CreateGUI()
        {
            var root = rootVisualElement;
            m_VisualTreeAsset.CloneTree(root);
            root.Q<Label>("Folders").text = string.Join(" · ", Folders);
            var status = root.Q<Label>("Status");
            root.Q<Button>("CreateStructure").clicked += () =>
            {
                if (!EnsureFolder("Assets", "_ProjectResources"))
                {
                    status.text = $"Не удалось создать {RootFolder}";
                    return;
                }

                foreach (var folder in Folders)
                {
                    if (EnsureFolder(RootFolder, folder)) continue;
                    status.text = $"Не удалось создать {RootFolder}/{folder}";
                    return;
                }

                status.text = "Все папки на месте.";
            };
        }

        private static bool EnsureFolder(string parent, string name)
        {
            string path = $"{parent}/{name}";
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, name);
            return AssetDatabase.IsValidFolder(path);
        }
    }
}
