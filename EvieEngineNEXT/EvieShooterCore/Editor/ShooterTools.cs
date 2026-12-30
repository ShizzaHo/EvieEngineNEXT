using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EvieShooterCore.Editor
{
    [CustomEditor(typeof(ShooterItem))]
    public sealed class ShooterItemEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if (!GUILayout.Button("Add feature")) return;
            var menu = new GenericMenu();
            foreach (var t in TypeCache.GetTypesDerivedFrom<ItemFeature>())
            {
                if (t.IsAbstract || t.ContainsGenericParameters || !t.IsDefined(typeof(SerializableAttribute), false) ||
                    t.GetConstructor(Type.EmptyTypes) == null) continue;
                var item = (ShooterItem)target;
                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(t.Name)),false,() =>
                {
                    if (!item) return;
                    Undo.RecordObject(item,"Add item feature");
                    item.features.Add((ItemFeature)Activator.CreateInstance(t));
                    EditorUtility.SetDirty(item);
                });
            }
            menu.ShowAsContext();
        }
    }

    public static class ShooterTools
    {
        private const string Root = "Assets/EvieEngineNEXT/EvieShooterCore/Demo/";

        [MenuItem("Evie Engine NEXT/Shooter Core/Open TheLastHope Inventory")]
        public static void OpenInventory()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode &&
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Root + "InventoryDemo.unity");
        }

        [MenuItem("Evie Engine NEXT/Shooter Core/Validate inventory")]
        public static void ValidateInventory()
        {
            const string folder = "Assets/EvieEngineNEXT/EvieShooterCore/Inventory/";
            var canvas = AssetDatabase.LoadAssetAtPath<GameObject>(folder+"Resources/EvieShooterCore/InventoryCanvas.prefab");
            if (!canvas || canvas.GetComponentsInChildren<Inventory.InventorySlotView>(true).Length != 6)
                throw new InvalidOperationException("InventoryCanvas: expected six slots");
            foreach (var t in canvas.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
                    throw new InvalidOperationException("Missing script on "+t.name);
            var view = new SerializedObject(canvas.GetComponentInChildren<Inventory.InventoryPanel>(true));
            foreach (var key in new[]{"content","itemPrefab","actionButtonPrefab","moneyText","weightText",
                "fillImage","searchInput","weaponToggle","ammoToggle","artefactToggle","consumableToggle"})
                if (!view.FindProperty(key).objectReferenceValue)
                    throw new InvalidOperationException("Missing reference: "+key);
            var row = (GameObject)view.FindProperty("itemPrefab").objectReferenceValue;
            if (!row.transform.Find("ItemList") || !row.transform.Find("ItemListOpenned/Scroll View/Viewport/Content"))
                throw new InvalidOperationException("Missing inventory row hierarchy");
            var defs = Array.ConvertAll(AssetDatabase.FindAssets("t:ShooterItem",new[]{folder+"Items"}),
                id => AssetDatabase.LoadAssetAtPath<ShooterItem>(AssetDatabase.GUIDToAssetPath(id)));
            var bag = new Loadout(defs);
            if (!bag.Add("OHOTA") || !bag.Add("ammoOHOTA",5) || bag.Reload(bag.Items[0])!=12 ||
                bag.Count("ammoOHOTA")!=4 || !bag.Add("marllpidro",4) || !bag.Add("kosuak",10) ||
                !bag.Add("ANALDESTROYER"))
                throw new InvalidOperationException("Inventory demo catalog check failed");
            var session = new Inventory.InventorySession(bag,1000,5000);
            if (!bag.Transfer(bag.Items[0],1,session.Storage) || !session.Restore(session.Export()) ||
                session.Storage.Items[0].Loaded!=12)
                throw new InvalidOperationException("Storage lost weapon data");
            Debug.Log("EvieShooterCore: inventory bindings, catalog, transfer and save checks passed.");
        }

        [MenuItem("Evie Engine NEXT/Shooter Core/Validate demo")]
        public static void Validate()
        {
            var defs = Array.ConvertAll(AssetDatabase.FindAssets("t:ShooterItem",new[]{Root+"Items"}),
                id => AssetDatabase.LoadAssetAtPath<ShooterItem>(AssetDatabase.GUIDToAssetPath(id)));
            var bag = new Loadout(defs);
            if (!bag.Add("vector",2) || !bag.Add("round",37) || !bag.Add("breaker") ||
                !bag.Add("shell",6) || !bag.Add("chip") || !bag.Add("med"))
                throw new InvalidOperationException("Missing demo definitions");
            var a=bag.Items[0];
            var b=bag.Items[1];
            if (a == b || !bag.Equip(a,"primary") || !bag.Equip(b,"secondary") ||
                bag.Reload(a)!=30 || bag.Reload(b)!=7 || !bag.SpendRound(a) || b.Loaded!=7)
                throw new InvalidOperationException("Magazine isolation or reload failed");
            a.Data["finish"]="teal";
            if (!bag.Restore(bag.Export()) || bag.Equipped("primary").Loaded!=29 ||
                bag.Equipped("primary").Data["finish"]!="teal" || bag.Restore("[{}]"))
                throw new InvalidOperationException("Loadout round trip failed");
            if (bag.Items[2].Weapon?.pellets!=8 || bag.Items[4].Item.Get<Equipment>()==null ||
                bag.Items[5].Item.Get<Consumable>()==null)
                throw new InvalidOperationException("Missing item feature");
            Debug.Log("EvieShooterCore: demo catalog and loadout checks passed.");
        }
    }
}

