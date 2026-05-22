using UnityEngine;

namespace EvieEngineNEXT.GameSystems.ItemsCore
{
    public enum GameItemsRarity
    {
        common,
        uncommon, 
        rare,
        epic,
        legendary
    }

    [CreateAssetMenu(
        fileName = "New Game Item",
        menuName = "Evie Engine NEXT/Игровые системы/Система предметов/Категории/Обычный",
        order = 0
    )]
    public class GameItem : ScriptableObject
    {
        public string itemTag = "default";
        
        public string id;

        public string name;
        public string description;

        public GameItemsRarity rarity;
        public Sprite icon;
    }
}
