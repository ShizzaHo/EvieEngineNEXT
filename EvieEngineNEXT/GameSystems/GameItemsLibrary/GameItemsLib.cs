using System.Collections.Generic;
using TriInspector;
using UnityEditor;
using UnityEngine;

namespace EvieEngineNEXT.GameSystems.ItemsCore
{
    [CreateAssetMenu(
        fileName = "New Game Item Library",
        menuName = "Evie Engine NEXT/Игровые системы/Система предметов/Создать библиотеку предметов"
    )]
    public class GameItemsLib : ScriptableObject
    {
        public GameItem[] items;

        public string itemTagForSearch = "default";
        
        [Button("Автоматически найти предметы по тегу")]
        public void AutomaticFinderItems()
        {
            #if UNITY_EDITOR
                List<GameItem> foundItems = new();

                // Ищем все GameItem в проекте
                string[] guids = AssetDatabase.FindAssets("t:GameItem");

                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);

                    GameItem item =
                        AssetDatabase.LoadAssetAtPath<GameItem>(path);

                    if (item == null)
                        continue;

                    // Проверяем совпадение тега
                    if (item.itemTag == itemTagForSearch)
                    {
                        foundItems.Add(item);
                    }
                }

                // Обновляем массив
                items = foundItems.ToArray();

                // Сохраняем изменения
                EditorUtility.SetDirty(this);
                AssetDatabase.SaveAssets();

                Debug.Log(
                    $"[GameItemsLib] Найдено {items.Length} предметов " +
                    $"с тегом '{itemTagForSearch}'",
                    this
                );
            #endif
        }
    }
}