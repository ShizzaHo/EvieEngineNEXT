using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace EvieEngineNEXT.Editor
{
    public class SetupWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset m_VisualTreeAsset = default;

        [MenuItem("Evie Engine NEXT/Другое/Окно установки")]
        public static void ShowExample()
        {
            SetupWindow wnd = GetWindow<SetupWindow>();
            wnd.titleContent = new GUIContent("SetupWindow");
        }

        public void CreateGUI()
        {
            // Each editor window contains a root VisualElement object
            VisualElement root = rootVisualElement;

            // Instantiate UXML
            VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
            root.Add(labelFromUXML);

            Button setupButton = root.Q<Button>("CreateStructure");
            setupButton.clicked += OnCreateBasicProjectStructure;
        }

        private void OnCreateBasicProjectStructure()
        {
            const string rootFolder = "Assets/ProjectResources";

            if (!AssetDatabase.IsValidFolder(rootFolder))
            {
                AssetDatabase.CreateFolder("Assets", "ProjectResources");
            }

            string[] folders =
            {
                "Models",
                "Other",
                "Resources",
                "Scenes",
                "Textures",
                "UI"
            };

            // Создаём вложенные папки
            foreach (string folder in folders)
            {
                string folderPath = $"{rootFolder}/{folder}";

                if (!AssetDatabase.IsValidFolder(folderPath))
                {
                    AssetDatabase.CreateFolder(rootFolder, folder);
                }
            }

            const string philosophyFile =
                "Assets/EvieEngineNEXT/EENEXT/editor/setup/Special/projectStructurePhilosophy.txt";
            string absolutePath = Path.GetFullPath(philosophyFile);
            EditorUtility.OpenWithDefaultApp(absolutePath);

            AssetDatabase.Refresh();

            Debug.Log("Базовая структура проекта создана.");
        }
    }
}