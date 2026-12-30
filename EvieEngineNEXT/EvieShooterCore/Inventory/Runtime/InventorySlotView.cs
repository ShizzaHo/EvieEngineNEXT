using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EvieShooterCore.Inventory
{
    public sealed class InventorySlotView : MonoBehaviour, IDropHandler, IPointerClickHandler
    {
        [SerializeField] private int slotType, slotIndex;
        [SerializeField] private Image icon;
        private InventoryPanel panel;
        internal string Key => slotType == 0 ? (slotIndex == 0 ? "primary" : "secondary") :
            panel.AccessoryKey(slotIndex);

        internal void Refresh(InventoryPanel owner)
        {
            panel = owner;
            if (!icon) icon = transform.Find("Icon").GetComponent<Image>();
            var entry = panel.Bag.Equipped(Key);
            icon.sprite = entry == null ? null : panel.Icon(entry.Item);
            icon.enabled = icon.sprite;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.color = Color.white;
            if (!TryGetComponent<InventoryDrag>(out var drag)) drag = gameObject.AddComponent<InventoryDrag>();
            drag.Bind(owner,entry);
        }

        public void OnDrop(PointerEventData e)
        {
            if (e.pointerDrag && e.pointerDrag.TryGetComponent<InventoryDrag>(out var drag))
                panel.Equip(drag.Entry,Key);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (e.dragging) return;
            var entry = panel.Bag.Equipped(Key);
            if (entry != null) panel.Equip(entry,null);
        }
    }
}
