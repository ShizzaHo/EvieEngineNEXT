using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using EvieEngineNEXT.Managers;
using static EvieShooterCore.Demo.RangeArt;

namespace EvieShooterCore.Demo
{
    public sealed class ShooterRange : MonoBehaviour
    {
        public ShooterItem[] catalog;
        public bool inventoryDemo;
        public GameObject inventoryCanvas;
        private RangeArt art;
        private AudioClip lightShot, heavyShot;
        private ShooterInput input;
        private RangeHud hud;
        private GameStateFlow flow;
        private const int ViewLayer = 30;

        void Awake()
        {
            art = new RangeArt();
            flow = StateManager.Game;
            flow.TrySet(GameState.Gameplay, "Training range");
            var bag = new Loadout(catalog);
            foreach (var item in catalog)
                bag.Add(item.id, inventoryDemo ? item.id switch { "ammoOHOTA" => 5, "marllpidro" => 4, "kosuak" => 10, _ => 1 } : item.id switch { "round" => 150, "shell" => 30, "med" => 3, "boost" => 2, _ => 1 });
            if (!inventoryDemo)
            {
                foreach (var entry in bag.Items)
                    if (entry.Weapon != null) bag.Equip(entry, entry.Weapon.automatic ? "primary" : "secondary");
                bag.Reload(bag.Equipped("primary"));
                bag.Reload(bag.Equipped("secondary"));
            }
            CreatePlayer(bag);
            CreateRange();
            if (inventoryDemo) flow.TryPush(GameState.Inventory);
        }

        void CreatePlayer(Loadout bag)
        {
            var player = Group(transform,"Player",new(0,1.01f,0)).gameObject;
            player.SetActive(false);
            player.tag = "Player";
            player.layer = 2;
            var cap = player.AddComponent<CapsuleCollider>();
            cap.radius = .36f;
            cap.height = 2;
            var rb = player.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            var stats = player.AddComponent<ShooterStats>();
            stats.Initialize(bag);
            var motor = player.AddComponent<ShooterMotor>();
            motor.rb = rb;
            motor.useSingleton = true;
            motor.walkSpeed = 4.7f;
            motor.sprintSpeed = 8.6f;
            motor.crouchSpeed = 2.7f;
            motor.probeRadius = cap.radius;
            motor.groundDistance = 1.03f;
            var eye = Group(player.transform,"Eye",new(0,.68f,0));

            var cameraObject = Group(transform,"Main Camera",eye.position).gameObject;
            cameraObject.SetActive(false);
            cameraObject.tag = "MainCamera";
            var cam = cameraObject.AddComponent<Camera>();
            cam.fieldOfView = 72;
            cam.nearClipPlane = .05f;
            cam.farClipPlane = 150;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.49f,.65f,.73f);
            cam.cullingMask &= ~(1 << ViewLayer);
            cameraObject.AddComponent<AudioListener>();
            var look = cameraObject.AddComponent<FPCCamera>();
            look.player = motor;
            look.useSingleton = true;
            look.outputCamera = cam;
            look.anchorPosition = eye;
            motor.cameraTransform = look.transform;

            var weapons = player.AddComponent<WeaponSystem>();
            weapons.Bind(stats,cam);
            input = player.AddComponent<ShooterInput>();
            input.look = look;
            input.motor = motor;
            input.weapons = weapons;
            input.inventory=player.AddComponent<Inventory.InventoryHost>();
            input.inventory.enableExchange=true;
            input.inventory.Bind(stats,cam,inventoryCanvas);
            foreach(var item in catalog)
                if(item.allowSell) input.inventory.Session.Merchant.Add(item.id, item.Capacity > 1 ? 5 : 1);
            var rig = Group(look.transform,"Hands camera",Vector3.zero).gameObject;
            rig.layer = ViewLayer;
            var overlay = rig.AddComponent<Camera>();
            overlay.fieldOfView = 64;
            overlay.nearClipPlane = .015f;
            overlay.farClipPlane = 4;
            overlay.cullingMask = 1 << ViewLayer;
            var data = overlay.GetUniversalAdditionalCameraData();
            data.renderType = CameraRenderType.Overlay;
            var stack = cam.GetUniversalAdditionalCameraData().cameraStack;
            if (stack != null) stack.Add(overlay);
            else { overlay.enabled = false; cam.cullingMask |= 1 << ViewLayer; }
            var hands = rig.AddComponent<HandsView>();
            hands.weapons = weapons;
            hands.motor = motor;
            hands.look = look;
            hands.effects = rig.AddComponent<AudioSource>();
            var audio = AudioSettingsManager.Instance;
            if (audio && audio.Mixer)
            {
                var groups = audio.Mixer.FindMatchingGroups("SFX");
                if (groups.Length > 0) hands.effects.outputAudioMixerGroup = groups[0];
            }
            lightShot = Shot(false);
            heavyShot = Shot(true);
            hands.SoundFallback = w => w.melee ? null : w.pellets > 1 ? heavyShot : lightShot;
            hands.BuildFallback = art.Build;
            hud = gameObject.AddComponent<RangeHud>();
            hud.Bind(input);
            player.SetActive(true);
            cameraObject.SetActive(true);
        }

        void CreateRange()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.56f,.62f,.69f);
            var sun = Group(transform,"Sun",Vector3.up*6).gameObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48,-38,0);
            sun.intensity = 1.55f;
            sun.shadows = LightShadows.Soft;
            var floor = Group(transform,"Range 07",Vector3.zero);
            void Block(string n,Vector3 p,Vector3 s,int color,bool solid=false) => art.Part(floor,n,p,s,color,solid);
            Block("Deck",new(0,-.2f,16),new(30,.4f,46),0x52636A,true);
            for(int i=-3;i<=3;i++)
            {
                Block("Lane",new(i*4,.006f,16),new(.045f,.01f,45),Mist);
                for(int j=1;j<=6;j++)
                    Block("Tick",new(i*4,.012f,5*j),new(.6f,.01f,.07f),White);
            }
            Block("Firing line",new(0,.009f,3.8f),new(29,.015f,.16f),Orange);
            foreach(int side in new[]{-1,1})
            {
                Block("End wall",new(0,3,16+side*22.5f),new(30,6,1),Ink,true);
                Block("Wall",new(side*14.5f,2.1f,16),new(1,4.2f,46),Steel,true);
                Block("Guide",new(side*13.98f,1.1f,16),new(.04f,.16f,44),Orange);
                for(int j=0;j<8;j++)
                {
                    float z=-5+j*6;
                    Block("Pillar",new(side*13.8f,3,z),new(.55f,6,.61f),Ink,true);
                    Block("Lamp",new(side*13.49f,3.1f,z),new(.07f,1.8f,.14f),Ice);
                    Block("Skyline",new(side*20,0,z),new(6,12+(j*13%9),5),0x667985);
                }
                for(int i=0;i<3;i++)
                {
                    var pos=new Vector3(side*6,.68f,6+i*11);
                    Block("Cover",pos,new(3,1.36f,1.4f),Ink,true);
                    Block("Stripe",pos+new Vector3(0,.41f,-.71f),new(2.94f,.11f,.03f),Orange);
                }
            }
            for(int i=-3;i<=3;i++)
            {
                Block("Backstop",new(i*4,2.48f,37.4f),new(3.88f,5,.22f),Steel);
                Block("Strip",new(i*4,4.72f,37.22f),new(3.3f,.11f,.14f),Ice);
                var t=Group(floor,"Target "+(i+4),new(i*3.25f,1.65f, i==0?10:14+Mathf.Abs(i)*5));
                var target=t.gameObject.AddComponent<RangeTarget>();
                target.Init(art,i%2==0?0:1.75f);
                target.Down=()=>hud.Score++;
            }
            int index=0;
            foreach(var item in catalog)
            {
                if(item.id!="round" && item.id!="shell" && item.id!="med") continue;
                var pos=new Vector3(-2.2f, .85f, .4f+index++*.85f);
                Block("Rack",pos-Vector3.up*.48f,new(.83f,.74f,.79f),Ink,true);
                var box=art.Part(floor,item.id,pos,new(.56f,.27f,.43f),item.id=="med"?Orange:Ice,true);
                var pickup=box.gameObject.AddComponent<ShooterPickup>();
                pickup.item=item;
                pickup.amount=item.id=="med"?1:item.id=="round"?60:12;
            }
        }

        void OnDestroy()
        {
            if (flow != null && flow.IsPaused) flow.TryResume();
            if (flow != null && flow.Is(GameState.Inventory)) flow.TryPop(GameState.Inventory);
            art?.Dispose();
            if (lightShot) Destroy(lightShot);
            if (heavyShot) Destroy(heavyShot);
        }
    }
}
