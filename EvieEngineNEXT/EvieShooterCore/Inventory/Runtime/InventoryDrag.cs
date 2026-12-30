using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EvieShooterCore.Inventory
{
    public sealed class InventoryDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private InventoryPanel panel;
        private Image ghost;
        public StackEntry Entry { get; private set; }
        internal void Bind(InventoryPanel owner,StackEntry item) { panel=owner; Entry=item; }

        public void OnBeginDrag(PointerEventData e)
        {
            if (Entry == null || !panel.Bag.Owns(Entry)) return;
            ghost = new GameObject("Drag",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            ghost.transform.SetParent(panel.transform.root,false);
            ghost.raycastTarget=false;
            ghost.preserveAspect=true;
            ghost.sprite=panel.Icon(Entry.Item);
            ghost.rectTransform.sizeDelta=new Vector2(108,70);
            OnDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (ghost) ghost.transform.position=e.position;
        }

        public void OnEndDrag(PointerEventData e) => Clear();
        private void OnDisable() => Clear();
        private void Clear() { if (ghost) Destroy(ghost.gameObject); }
    }

    internal sealed class ReturnToBag : MonoBehaviour, IDropHandler
    {
        public InventoryPanel Panel;
        public void OnDrop(PointerEventData e)
        {
            if (e.pointerDrag && e.pointerDrag.TryGetComponent<InventoryDrag>(out var drag) &&
                drag.Entry?.Slot != null) Panel.Equip(drag.Entry,null);
        }
    }
}
