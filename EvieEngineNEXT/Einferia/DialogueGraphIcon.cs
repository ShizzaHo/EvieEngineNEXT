using UnityEditor;
using UnityEngine;

namespace EvieEngineNEXT.Einferia.Editor
{
    [InitializeOnLoad]
    public static class EinferiaGraphIcon
    {
        private static Texture2D icon;

        static EinferiaGraphIcon()
        {
            icon = AssetDatabase.LoadAssetAtPath<Texture2D>(
                "Assets/EvieEngineNEXT/Einferia/other/EinferiaIcon.png"
            );

            EditorApplication.projectWindowItemOnGUI += DrawIcon;
        }

        private static void DrawIcon(string guid, Rect selectionRect)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (!path.EndsWith(".einferiadialog"))
                return;

            if (icon == null)
                return;

            // Сохраняем пропорции
            float size = Mathf.Min(selectionRect.width, selectionRect.height);
            float x = selectionRect.x + (selectionRect.width - size) / 2f;
            float y = selectionRect.y + (selectionRect.height - size) / 2f;

            Rect iconRect = new Rect(x, y - 8, size, size);

            GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, true);
        }
    }
}