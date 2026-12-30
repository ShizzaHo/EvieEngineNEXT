using UnityEngine;
using EvieEngineNEXT.Managers;

namespace EvieShooterCore.Demo
{
    public sealed class RangeHud : MonoBehaviour
    {
        public int Score;
        private ShooterInput input;
        private WeaponSystem guns;
        private ShooterStats stats;
        private float hitUntil, bannerUntil;
        private string banner;
        
        private GUIStyle label, bold;
        private string SaveKey => "EvieShooterCore." + gameObject.scene.name + ".v2";
        private static readonly Color Mint = new(.28f,.96f,.86f);
        private static readonly Color Ember = new(1,.51f,.28f);
        private static readonly Color Panel = new(.03f,.075f,.095f,.93f);

        public void Bind(ShooterInput controls)
        {
            input = controls;
            guns = controls.weapons;
            stats = guns.stats;
            guns.Impact += Mark;
        }

        private void OnDestroy() { if (guns) guns.Impact -= Mark; }
        private void Mark(Vector3 point, bool hit) { if (hit) hitUntil = Time.time + .12f; }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                var json = input.inventory.Session.Export();
                if (DataManager.Instance) DataManager.Instance.SetData(SaveKey,json);
                PlayerPrefs.SetString(SaveKey,json);
                PlayerPrefs.Save();
                Notify("Комплект сохранён");
            }
            if (Input.GetKeyDown(KeyCode.F9))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                if (DataManager.Instance && DataManager.Instance.TryGetData<string>(SaveKey,out var cached)) json=cached;
                Notify(input.inventory.Restore(json) ? "Комплект восстановлен" : "Нет подходящего сохранения");
            }
            if (input.CanAct && Input.GetKeyDown(KeyCode.H)) stats.TakeDamage(Mathf.Min(25,stats.Health-1));
        }

        private void Notify(string text) { banner=text; bannerUntil=Time.unscaledTime+2; }
        static void Fill(float x,float y,float w,float h,Color c)
        {
            var old=GUI.color;
            GUI.color=c;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=old;
        }

        void Text(float x,float y,string text,int size,Color color,bool strong=false,
            float width=520, TextAnchor align=TextAnchor.MiddleLeft)
        {
            var style=strong?bold:label;
            style.fontSize=size;
            style.normal.textColor=color;
            style.alignment=align;
            GUI.Label(new Rect(x,y,width,size+12),text,style);
        }

        void OnGUI()
        {
            if (!input || !stats) return;
            if (StateManager.Game.Is(GameState.Inventory))
            {
                if (Time.unscaledTime<bannerUntil) GUI.Box(new Rect(Screen.width/2-145,12,290,32),banner);
                return;
            }
            label ??= new GUIStyle(GUI.skin.label);
            bold ??= new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
            var matrix=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            if (scale<=0) return;
            float w=Screen.width/scale,h=Screen.height/scale,cx=w/2,cy=h/2;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            var flow=StateManager.Game;
            var gun=guns.Current;
            Fill(26,25,275,68,Panel);
            Fill(26,25,4,68,Mint);
            Text(44,30,"EVIE    /    ПОЛИГОН   07",14,Mint,true);
            Text(44,51,$"Мишени   {Score:00}",23,Color.white,true);
            Fill(w-458,25,432,68,Panel);
            Text(w-441,31,"1 / 2   Оружие     R   Перезарядка     E   Подбор",15,Color.white);
            Text(w-441,58,"TAB   Рюкзак      H   Урон      P   Пауза",15,Mint);
            Fill(26,h-104,260,78,Panel);
            Text(43,h-100,$"HP   {stats.Health:0}     /     {stats.MaxHealth:0}",17,Color.white,true);
            Fill(45,h-67,224,7,Color.gray);
            Fill(45,h-67,224*stats.Health/stats.MaxHealth,7,Ember);
            Fill(45,h-49,224,5,Color.gray);
            Fill(45,h-49,224*stats.Stamina/stats.MaxStamina,5,Mint);
            if (gun != null && gun.Weapon.melee)
                Text(w-286,h-76,gun.Item.name,19,Mint,true,266);
            if (gun != null && !gun.Weapon.melee)
            {
                Fill(w-286,h-104,260,78,Panel);
                Text(w-268,h-100,gun.Item.name,15,Mint,true);
                Text(w-268,h-76,$"{gun.Loaded:00}   /   {stats.Bag.Count(gun.Weapon.ammoId):000}",30,Color.white,true);
                if (guns.Reloading) Fill(w-286,h-29,260*guns.ReloadProgress,3,Ember);
                if (gun.Loaded==0 && !guns.Reloading)
                    Text(cx-200,cy+55,"R    ПЕРЕЗАРЯДКА",15,Ember,true,400,TextAnchor.MiddleCenter);
            }
            if (input.CanAct)
            {
                bool hit=Time.time<hitUntil;
                if (!guns.Aiming || hit)
                {
                    Color tone=hit?Ember:Color.white;
                    foreach(int i in new[]{-1,1})
                    {
                        Fill(cx+(i>0?5:-12),cy-1,7,2,tone);
                        Fill(cx-1,cy+(i>0?5:-12),2,7,tone);
                    }
                }
                if (input.Nearby) Text(cx-250,cy+25,"E    "+input.Nearby.item.name,17,Mint,true,500,TextAnchor.MiddleCenter);
            }
            
            if (flow.IsPaused)
            {
                Fill(0,0,w,h,new Color(0,0,0,.65f));
                Text(cx-200,cy-60,"ПАУЗА",30,Mint,true,400,TextAnchor.MiddleCenter);
                if (GUI.Button(new Rect(cx-110,cy,220,44),"Продолжить")) flow.TryResume();
            }
            if (Time.unscaledTime<bannerUntil) Text(cx-220,36,banner,18,Mint,true,440,TextAnchor.MiddleCenter);
            GUI.matrix=matrix;
        }

    }
}
