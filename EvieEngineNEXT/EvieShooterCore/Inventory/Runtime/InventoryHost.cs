using System.Collections.Generic;
using EvieEngineNEXT.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace EvieShooterCore.Inventory
{
    [DisallowMultipleComponent]
    public sealed class InventoryHost : MonoBehaviour
    {
        public bool enableExchange, english;
        public int startingMoney = 1000, merchantBudget = 5000;
        public GameObject pickupPrefab;
        public InventorySession Session { get; private set; }
        public ShooterStats Stats { get; private set; }
        public bool Editing => panel && canvas.activeSelf && panel.Editing;
        public bool Back() => panel && panel.Back();
        private InventoryPanel panel;
        private GameObject canvas;
        private GameStateFlow flow;
        private Camera sight;
        private readonly List<GameObject> drops = new();

        public void Bind(ShooterStats owner, Camera camera, GameObject existingCanvas = null)
        {
            if (Session != null) return;
            Stats=owner;
            sight=camera;
            Session=new InventorySession(owner.Bag,startingMoney,merchantBudget);
            if (existingCanvas)
            {
                canvas=existingCanvas;
                canvas.SetActive(false);
                panel=canvas.GetComponentInChildren<InventoryPanel>(true);
                panel.Bind(this);
            }
            flow=StateManager.Game;
            flow.Changed+=StateChanged;
            if(flow.Is(GameState.Inventory)) Open();
        }

        private void StateChanged(StateChange change)
        {
            if(change.To==GameState.Inventory) Open();
            else if(canvas) canvas.SetActive(false);
        }

        private void Open()
        {
            if(!EventSystem.current && !FindAnyObjectByType<EventSystem>())
                new GameObject("Inventory events",typeof(EventSystem),typeof(InputSystemUIInputModule));
            if(!canvas)
            {
                var prefab=Resources.Load<GameObject>("EvieShooterCore/InventoryCanvas");
                canvas=Instantiate(prefab);
                panel=canvas.GetComponentInChildren<InventoryPanel>(true);
                panel.Bind(this);
            }
            canvas.SetActive(true);
            panel.Show();
        }

        public bool Drop(StackEntry entry,int amount)
        {
            if(!sight || !Session.Player.Owns(entry) || !entry.Item.allowDrop) return false;
            var parcel=Session.Player.EmptyCopy(1);
            if(!Session.Player.Transfer(entry,amount,parcel)) return false;
            var origin=sight.transform.position;
            var dir=Vector3.ProjectOnPlane(sight.transform.forward,Vector3.up).normalized;
            var pos=origin+dir*1.35f;
            if(Physics.Raycast(origin,dir,out var wall,1.35f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                pos=wall.point-dir*.25f;
            if(Physics.Raycast(pos,Vector3.down,out var ground,4,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                pos=ground.point+Vector3.up*.16f;
            var go=pickupPrefab?Instantiate(pickupPrefab):GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name=entry.Item.name;
            go.transform.position=pos;
            if(!pickupPrefab) go.transform.localScale=new Vector3(.38f,.3f,.32f);
            if(!go.TryGetComponent<ShooterPickup>(out var pickup)) pickup=go.AddComponent<ShooterPickup>();
            pickup.item=entry.Item;
            pickup.amount=amount;
            pickup.Contents=parcel;
            drops.Add(go);
            return true;
        }

        public bool Restore(string json)
        {
            if(!Session.Restore(json)) return false;
            foreach(var go in drops) if(go) Destroy(go);
            drops.Clear();
            if(canvas && canvas.activeSelf) panel.Show();
            return true;
        }

        private void OnDestroy()
        {
            if(flow!=null) flow.Changed-=StateChanged;
            if(panel) panel.Unbind();
            if(canvas) Destroy(canvas);
        }
    }
}
