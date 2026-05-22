using System;
using EvieEngineNEXT.GameSystems.ItemsCore;
using UnityEngine;


namespace EvieEngineNEXT.GameSystems.InventoryCore
{
    [Serializable]
    public class InventorySlot
    {
        public string itemID;
        public int count;
    }
    
    [Serializable]
    public class InventorySlotTest: InventorySlot
    {
        public int count2;
        public int count3;
    }
}