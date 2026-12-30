using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EvieShooterCore.Inventory
{
    // Field names preserve the original InventoryCanvas bindings.
    public sealed class InventoryPanel : MonoBehaviour
    {
        [SerializeField] private Transform content;
        [SerializeField] private GameObject itemPrefab, actionButtonPrefab;
        [SerializeField] private TMP_Text moneyText, weightText;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_InputField searchInput;
        [SerializeField] private Toggle weaponToggle, ammoToggle, artefactToggle, consumableToggle;
        [SerializeField] private Sprite ammoSprite, weaponSprite, artefactSprite, consumableSprite;
        private InventorySlotView[] slots;
        private ItemQuantityWindow quantity;
        private InventoryHost host;
        private StackEntry selected;
        private bool dirty;
        private GameObject details;
        private Loadout source;
        private string notice;
        private float hideNotice, lastMax;
        internal Loadout Bag => host.Session.Player;
        private InventorySession Session => host.Session;
        private bool English => host.english;
        private string L(string ru,string en) => English ? en : ru;
        private string Title(ShooterItem item) => English && !string.IsNullOrEmpty(item.englishName) ? item.englishName : item.name;
        private string Description(ShooterItem item) => English && !string.IsNullOrEmpty(item.englishDescription) ? item.englishDescription : item.description;
        internal string AccessoryKey(int index)
        {
            // Fixed-slot items from the original range keep their legacy save keys.
            foreach (var e in Bag.Items)
            {
                string key=e.Item.Get<Equipment>()?.slot;
                if(index==0 && key=="charm") return key;
                if(index==1 && key=="vest") return key;
            }
            return index==0 ? "artefact" : "artefact"+(index+1);
        }

        internal bool Editing => searchInput.isFocused;

        internal void Bind(InventoryHost owner)
        {
            host=owner;
            source=Bag;
            slots=GetComponentsInChildren<InventorySlotView>(true);
            quantity=GetComponent<ItemQuantityWindow>();
            content.parent.gameObject.AddComponent<ReturnToBag>().Panel=this;
            searchInput.onValueChanged.AddListener(_=>Invalidate());
            foreach(var t in new[]{weaponToggle,ammoToggle,artefactToggle,consumableToggle})
                t.onValueChanged.AddListener(_=>Invalidate());
            foreach(var collection in new[]{Bag,Session.Storage,Session.Merchant})
                collection.Changed+=Invalidate;
            if(English)
            {
                foreach(var t in transform.root.GetComponentsInChildren<TMP_Text>(true))
                    t.text=t.text.Trim() switch
                    {
                        "Инвентарь"=>"Inventory", "Экипировка"=>"Equipment", "ОБЩИЙ ВЕС"=>"WEIGHT",
                        "Оружие"=>"Weapons", "Усиления"=>"Enhancements", "Отмена"=>"Cancel",
                        "Применить"=>"Apply", "Поиск предмета..."=>"Search items...",
                        "Выберите нужное количество"=>"Choose quantity", _=>t.text
                    };
            }
            dirty=true;
        }

        internal void Unbind()
        {
            if (!host) return;
            foreach(var collection in new[]{Bag,Session.Storage,Session.Merchant})
                collection.Changed-=Invalidate;
        }

        internal void Show()
        {
            source=Bag;
            selected=null;
            quantity.Close();
            CloseDetails();
            var animator=transform.root.GetComponent<Animator>();
            if(animator) { animator.updateMode=AnimatorUpdateMode.UnscaledTime; animator.Play("Base Layer.Show",0,0); }
            Rebuild();
        }

        internal bool Back()
        {
            if(details) { CloseDetails(); return true; }
            if(quantity.CurrentItem) { quantity.Cancel(); return true; }
            if(Editing) { searchInput.DeactivateInputField(); return true; }
            return false;
        }

        void Invalidate() => dirty=true;
        private void LateUpdate()
        {
            if(!host) return;
            if(dirty) Rebuild();
            if(lastMax!=host.Stats.MaxWeight) Weight();
            if(notice!=null && Time.unscaledTime>hideNotice) { notice=null; Balance(); }
        }

        private void Balance()
        {
            moneyText.text=notice ?? (source==Session.Merchant ? L("Торговец ","Trader ")+Session.MerchantMoney : Session.Money.ToString())+" DC";
        }

        private void Warn(string message)
        {
            notice=message;
            hideNotice=Time.unscaledTime+1.6f;
            Balance();
        }

        private void Weight()
        {
            lastMax=host.Stats.MaxWeight;
            float kg=Bag.Weight;
            fillImage.fillAmount=Mathf.Clamp01(kg/lastMax);
            weightText.text=$"{kg:0.#}/{lastMax:0.#} "+L("кг","kg");
            weightText.enableAutoSizing=true;
            weightText.fontSizeMin=10;
            weightText.color=kg>lastMax?new Color(1,.4f,.3f):Color.white;
        }

        private int Kind(ShooterItem item)
        {
            if(item.Get<WeaponSpec>()!=null) return 1;
            if(item.Get<Equipment>()!=null) return 2;
            if(item.Get<Consumable>()!=null || item.Get<IUseAction>()!=null) return 3;
            return string.Equals(item.itemTag,"ammo",StringComparison.OrdinalIgnoreCase)?4:0;
        }

        private Sprite TypeIcon(ShooterItem item) => Kind(item) switch
        {
            1=>weaponSprite, 2=>artefactSprite, 3=>consumableSprite, 4=>ammoSprite, _=>item.icon
        };
        internal Sprite Icon(ShooterItem item) => item.icon ? item.icon : TypeIcon(item);

        private bool Pass(ShooterItem item,string query)
        {
            bool Matches(string s)=>s?.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0;
            if(query.Length>0 && !Matches(Title(item)) && !Matches(Description(item)) && !Matches(item.id)) return false;
            if(!weaponToggle.isOn && !ammoToggle.isOn && !artefactToggle.isOn && !consumableToggle.isOn) return true;
            return Kind(item) switch {1=>weaponToggle.isOn,2=>artefactToggle.isOn,3=>consumableToggle.isOn,4=>ammoToggle.isOn,_=>false};
        }

        internal void Equip(StackEntry entry,string slot)
        {
            if(entry==null || !Bag.Equip(entry,slot)) Warn(L("Не подходит","Wrong slot"));
        }

        static void Clear(Transform parent)
        {
            for(int i=parent.childCount-1;i>=0;i--)
            {
                var obj=parent.GetChild(i).gameObject;
                obj.SetActive(false);
                Destroy(obj);
            }
        }

        private void Rebuild()
        {
            dirty=false;
            Clear(content);
            foreach(var slot in slots) slot.Refresh(this);
            Balance();
            Weight();
            if(host.enableExchange) Navigation();
            var query=searchInput.text.Trim();
            foreach(var entry in source.Items)
            {
                if(!Pass(entry.Item,query)) continue;
                var row=Instantiate(itemPrefab,content);
                row.SetActive(true);
                bool open=entry==selected;
                Transform face=row.transform.Find(open?"ItemListOpenned":"ItemList");
                row.transform.Find(open?"ItemList":"ItemListOpenned").gameObject.SetActive(false);
                face.gameObject.SetActive(true);
                if(source==Bag) row.AddComponent<InventoryDrag>().Bind(this,entry);
                Populate(face,entry);
                if(open) Actions(face.Find("Scroll View/Viewport/Content"),entry);
                else face.GetComponent<Button>().onClick.AddListener(()=>{selected=entry;Invalidate();});
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        }

        void Navigation()
        {
            var bar=new GameObject("Inventory tabs",typeof(RectTransform),typeof(HorizontalLayoutGroup));
            bar.transform.SetParent(content,false);
            var layout=bar.GetComponent<HorizontalLayoutGroup>();
            layout.spacing=6;
            ((RectTransform)bar.transform).sizeDelta=new Vector2(0,44);
            void Tab(Loadout bag,string title)
            {
                ButtonFor(bar.transform,(source==bag?"• ":"")+title,()=>{source=bag;selected=null;Invalidate();});
            }
            Tab(Bag,L("Рюкзак","Bag"));
            Tab(Session.Storage,L("Ящик","Storage"));
            Tab(Session.Merchant,L("Магазин","Shop"));
        }

        void Populate(Transform root,StackEntry entry)
        {
            var item=entry.Item;
            void Label(string path,string value)
            {
                var t=root.Find(path);
                if(!t || !t.TryGetComponent<TMP_Text>(out var label)) return;
                label.text=value;
                label.enableAutoSizing=true;
                label.fontSizeMin=11;
                label.fontSizeMax=22;
                label.overflowMode=TextOverflowModes.Ellipsis;
            }
            string description=Description(item);
            Label("Name",Title(item)+(entry.Slot!=null?"  ◆":""));
            Label("Desc",string.IsNullOrWhiteSpace(description)?Details(entry):description);
            Label("Info_Weight",$"{item.weight*entry.Count:0.##} "+L("кг","kg"));
            Label("Info_Count",entry.Weapon!=null && !entry.Weapon.melee?$"{entry.Loaded} / {entry.Weapon.magazine}":$"× {entry.Count}");
            void Picture(string path,Sprite sprite)
            {
                var obj=root.Find(path);
                if(!obj || !obj.TryGetComponent<Image>(out var image)) return;
                image.enabled=sprite!=null;
                image.sprite=sprite;
                image.preserveAspect=true;
            }
            Picture("IconPanel/Icon",Icon(item));
            Picture("ItemType",TypeIcon(item));
        }

        string Details(StackEntry e)
        {
            var item=e.Item;
            var text=new StringBuilder($"{item.price} DC   •   {item.weight:0.##} "+L("кг","kg"));
            if(e.Weapon is WeaponSpec w)
            {
                text.Append($"   •   {w.damage.x}–{w.damage.y} × {w.pellets}   •   {w.range} "+L("м","m"));
                if(!w.melee) text.Append($"   •   {w.ammoId}   •   {w.reloadSeconds:0.##} s");
            }
            if(item.roundsPerUnit>1) text.Append($"   •   {item.roundsPerUnit} "+L("патронов","rounds"));
            var c=item.Get<Consumable>();
            if(c!=null) text.Append($"   •   HP +{c.healing}   •   STA +{c.stamina}   •   {c.duration} s");
            var list=c?.modifiers ?? item.Get<Equipment>()?.modifiers;
            if(list!=null) foreach(var m in list)
            {
                text.Append("   •   "+m.stat);
                if(m.flat!=0) text.Append($" {m.flat:+0.##;-0.##}");
                if(m.percent!=0) text.Append($" {m.percent:+0.##;-0.##}%");
            }
            return text.ToString();
        }

        void ButtonFor(Transform parent,string title,Action callback)
        {
            var button=Instantiate(actionButtonPrefab,parent);
            button.SetActive(true);
            button.GetComponentInChildren<TMP_Text>(true).text=title;
            button.GetComponent<Button>().onClick.AddListener(()=>callback());
        }

        private void CloseDetails()
        {
            if(details) Destroy(details);
            details=null;
        }

        private void ShowDetails(StackEntry entry)
        {
            CloseDetails();
            details=new GameObject("Item info",typeof(RectTransform),typeof(Image),typeof(Button));
            var overlay=(RectTransform)details.transform;
            overlay.SetParent(transform.root,false);
            overlay.anchorMin=Vector2.zero;
            overlay.anchorMax=Vector2.one;
            overlay.offsetMin=overlay.offsetMax=Vector2.zero;
            details.GetComponent<Image>().color=new Color(0,0,0,.84f);
            details.GetComponent<Button>().onClick.AddListener(CloseDetails);
            var card=new GameObject("Details",typeof(RectTransform),typeof(Image));
            var rect=(RectTransform)card.transform;
            rect.SetParent(overlay,false);
            rect.sizeDelta=new Vector2(740,480);
            card.GetComponent<Image>().color=new Color(.095f,.105f,.11f,.99f);
            var art=new GameObject("Item icon",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            art.transform.SetParent(rect,false);
            art.rectTransform.sizeDelta=new Vector2(165,105);
            art.rectTransform.anchoredPosition=new Vector2(-255,150);
            art.sprite=Icon(entry.Item);
            art.preserveAspect=true;
            void Line(string text,Vector2 position,Vector2 size,float font)
            {
                var t=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
                t.transform.SetParent(rect,false);
                t.font=moneyText.font;
                t.rectTransform.sizeDelta=size;
                t.rectTransform.anchoredPosition=position;
                t.fontSize=font;
                t.enableAutoSizing=true;
                t.fontSizeMin=14;
                t.fontSizeMax=font;
                t.alignment=TextAlignmentOptions.MidlineLeft;
                t.text=text;
            }
            Line(Title(entry.Item),new Vector2(100,155),new Vector2(470,100),34);
            Line(Description(entry.Item),new Vector2(0,33),new Vector2(664,126),23);
            Line(Details(entry),new Vector2(0,-95),new Vector2(664,114),22);
            ButtonFor(rect,L("Закрыть","Close"),CloseDetails);
            var close=(RectTransform)rect.GetChild(rect.childCount-1);
            close.anchorMin=close.anchorMax=close.pivot=Vector2.one*.5f;
            close.sizeDelta=new Vector2(180,46);
            close.anchoredPosition=new Vector2(0,-194);
        }

        void Actions(Transform parent,StackEntry entry)
        {
            Clear(parent);
            var owner=source;
            var item=entry.Item;
            void Add(string title,Action callback)=>ButtonFor(parent,title,callback);
            void Many(string title,Func<int,bool> operation)
            {
                void Run(int amount)
                {
                    if(!owner.Owns(entry) || !operation(amount)) Warn(L("Нет места / DC","Space / funds"));
                    Invalidate();
                }
                Add(title,()=>{ if(entry.Count>1) quantity.Open(item,entry.Count,Run); else Run(1); });
            }
            Add(L("Свернуть","Close"),()=>{selected=null;Invalidate();});
            Add(L("Подробнее","Details"),()=>ShowDetails(entry));
            if(owner==Session.Merchant)
                Many(L("Купить ","Buy ")+item.price, n=>Session.Trade(entry,n,true));
            else if(owner==Session.Storage)
                Many(L("Забрать","Take"),n=>owner.Transfer(entry,n,Bag));
            else
            {
                if(entry.Slot!=null) Add(L("Снять","Unequip"),()=>Equip(entry,null));
                else if(entry.Weapon!=null)
                {
                    Add(L("Слот I","Slot I"),()=>Equip(entry,"primary"));
                    Add(L("Слот II","Slot II"),()=>Equip(entry,"secondary"));
                }
                else if(item.Get<Equipment>() is Equipment gear)
                    Add(L("Надеть","Equip"),()=>
                    {
                        string slot=gear.slot;
                        if(slot=="artefact")
                            foreach(var s in slots)
                                if(s.Key.StartsWith("artefact",StringComparison.Ordinal)&&Bag.Equipped(s.Key)==null){slot=s.Key;break;}
                        Equip(entry,slot);
                    });
                if(Kind(item)==3) Add(L("Использовать","Use"),()=>host.Stats.Use(entry));
                if(item.allowDrop) Many(L("Выбросить","Drop"),n=>host.Drop(entry,n));
                if(host.enableExchange)
                {
                    Many(L("В ящик","Store"),n=>Bag.Transfer(entry,n,Session.Storage));
                    if(item.allowSell) Many(L("Продать ","Sell ")+item.price,n=>Session.Trade(entry,n,false));
                }
            }
        }
    }
}
