using System;
using UnityEngine;
using Unity.GraphToolkit.Editor;
using UnityEditor;

namespace EvieEngineNEXT.Einferia
{
    [Serializable]
    [Graph(AssetExtension)]
    public class Einferia : Graph
    {
        public const string AssetExtension = "einferiadialog";

        [MenuItem("Assets/Create/Evie Engine NEXT/Einferia/Создать новый граф диалога", false)]
        private static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<Einferia>();
        }
    }
}
