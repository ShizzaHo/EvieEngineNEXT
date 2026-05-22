using UnityEngine;

namespace EvieEngineNEXT.GameSystems.ItemsCore
{
    public class GameItemsRegistry : MonoBehaviour
    {
        [SerializeField] private GameItemsLib itemsLib;
        
        #region Singleton

        public static GameItemsRegistry Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        #endregion

        public GameItem GetItemFromID(string itemID)
        {
            if (itemsLib == null || itemsLib.items == null)
            {
                Debug.LogWarning("GameItemsLib не назначена.");
                return null;
            }

            foreach (GameItem item in itemsLib.items)
            {
                if (item == null)
                    continue;

                if (item.id == itemID)
                    return item;
            }

            Debug.LogWarning($"Предмет с ID '{itemID}' не найден.");
            return null;
        }

        public GameItem GetItemFromName(string itemName)
        {
            if (itemsLib == null || itemsLib.items == null)
            {
                Debug.LogWarning("GameItemsLib не назначена.");
                return null;
            }

            foreach (GameItem item in itemsLib.items)
            {
                if (item == null)
                    continue;

                if (item.name == itemName)
                    return item;
            }

            Debug.LogWarning($"Предмет с именем '{itemName}' не найден.");
            return null;
        }
    }
}