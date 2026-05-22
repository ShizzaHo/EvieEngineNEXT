using UnityEngine;

namespace EvieEngineNEXT.GameSystems.ItemsCore
{
    [CreateAssetMenu(
        fileName = "New Game Item",
        menuName = "Evie Engine NEXT/Игровые системы/Система предметов/Категории/Оружие"
    )]
    public class GameItemWeapon : GameItem
    {
        [Header("Настройка для оружия")]
        public float minDamage;
        public float maxDamage;
    }
}