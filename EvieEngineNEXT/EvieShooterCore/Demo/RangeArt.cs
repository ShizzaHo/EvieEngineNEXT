using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EvieShooterCore.Demo
{
    // All geometry and SFX are generated locally for the range.
    internal sealed class RangeArt
    {
        readonly Dictionary<int, Material> palette = new();
        readonly Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        public const int Ink=0x15222B, Steel=0x465964, Mist=0xB6C7C8, Orange=0xFF642D,
            Ice=0x43E3DC, Black=0x0C131B, Sand=0xAF8557, White=0xEFF5E9;
        public Material Paint(int rgb)
        {
            if (palette.TryGetValue(rgb, out var m)) return m;
            var c = (Color)new Color32((byte)(rgb >> 16),(byte)(rgb >> 8),(byte)rgb,255);
            m = new Material(shader) { color = c };
            m.SetFloat("_Smoothness",.32f);
            if (rgb == Ice || rgb == Orange || rgb == White)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * .72f);
            }
            return palette[rgb] = m;
        }

        public Transform Part(Transform parent, string name, Vector3 pos, Vector3 size, int color,
            bool solid = false, PrimitiveType shape = PrimitiveType.Cube)
        {
            var g = GameObject.CreatePrimitive(shape);
            g.name = name;
            var t = g.transform;
            t.SetParent(parent,false);
            t.localPosition = pos;
            t.localScale = size;
            if (!solid)
            {
                var collider = g.GetComponent<Collider>();
                collider.enabled = false;
                Object.Destroy(collider);
            }
            var renderer = g.GetComponent<Renderer>();
            renderer.sharedMaterial = Paint(color);
            if (!solid) renderer.shadowCastingMode = ShadowCastingMode.Off;
            return t;
        }

        public static Transform Group(Transform parent,string name,Vector3 position)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition = position;
            return t;
        }

        public GameObject Build(WeaponSpec w, Transform parent)
        {
            bool pump = w.pellets > 1;
            var root = Group(parent,pump ? "Breaker" : "Vector",Vector3.zero);
            int accent = pump ? Orange : Ice;
            Transform Box(string name,Vector3 pos,Vector3 size,int color) => Part(root,name,pos,size,color);
            void Tube(Vector3 pos,float diameter,float length,int color)
            {
                var tube = Part(root,"Barrel",pos,new(diameter,length/2,diameter),color,false,PrimitiveType.Cylinder);
                tube.localRotation = Quaternion.Euler(90,0,0);
            }
            if (w.melee)
            {
                var club = Group(root,"Baton",new(0,-.08f,0));
                club.localRotation=Quaternion.Euler(27,0,-12);
                Part(club,"Shaft",new(0,.12f,0),new(.038f,.24f,.038f),Steel,false,PrimitiveType.Cylinder);
                Part(club,"Handle",Vector3.zero,new(.044f,.105f,.044f),Ink,false,PrimitiveType.Cylinder);
                Part(club,"Head",new(0,.29f,0),new(.072f,.135f,.072f),Black,false,PrimitiveType.Cylinder);
                Part(club,"Band",new(0,.39f,0),new(.074f,.013f,.074f),Orange,false,PrimitiveType.Cylinder);
                Hand(root,false,new(.032f,-.08f,0),Orange);
                return root.gameObject;
            }
            Box("Stock",new(0,-.024f,-.157f),new(.064f,.078f,.215f),Ink);
            Box("Receiver",new(0,0,.026f),new(.078f,.096f,.28f),Steel);
            Box("Slide",new(0,.034f,.028f),new(.083f,.028f,.23f),Ink);
            Box("Mark",new(0,.049f,-.049f),new(.076f,.005f,.017f),accent);
            Box("Grip",new(0,-.098f,-.058f),new(.052f,.138f,.054f),Black).localRotation=Quaternion.Euler(-14,0,0);
            Tube(new(0,.01f,.345f),pump?.052f:.033f,.41f,Black);
            Tube(new(0,.01f,.54f),.058f,.07f,Steel);
            if (pump) Tube(new(0,-.041f,.335f),.041f,.39f,Steel);
            else Box("Magazine",new(0,-.116f,.079f),new(.046f,.18f,.077f),Ink).localRotation=Quaternion.Euler(-9,0,0);
            Box("Handguard",new(0,0,.258f),new(.075f,.077f,.198f),pump?Sand:Ink);
            for (int i=0;i<9;i++)
                Box("Rail",new(0,.044f,.15f+i*.022f),new(.047f,.012f,.012f),Steel);
            foreach (int side in new[]{-1,1})
            {
                Box("Rear sight",new(.018f*side,.066f,-.061f),new(.009f,.041f,.018f),Black);
                Box("Tritium",new(.017f*side,.082f,-.071f),new(.005f,.005f,.002f),accent);
                Box("Plate",new(.04f*side,.001f,.033f),new(.005f,.028f,.117f),Ink);
                for(int i=0;i<4;i++)
                    Box("Vent",new(.043f*side,.003f,.012f+i*.019f),new(.003f,.014f,.009f),Steel);
            }
            Box("Front sight",new(0,.053f,.414f),new(.009f,.054f,.014f),Ink);
            Box("Bead",new(0,.083f,.414f),new(.007f,.007f,.012f),accent);
            var flash = Group(root,"Flash",new(0,.01f,.61f));
            for(int i=0;i<3;i++)
                Part(flash,"Gas",Vector3.zero,new(.023f,.143f,.2f),i==0?White:Orange)
                    .localRotation=Quaternion.Euler(0,0,i*60);
            Hand(root,false,new(.045f,-.095f,-.062f),accent);
            Hand(root,true,new(-.044f,-.053f,.249f),accent);
            return root.gameObject;
        }

        void Hand(Transform gun,bool left,Vector3 pos,int accent)
        {
            float side=left?-1:1;
            var palm=Group(gun,left?"Support":"Trigger",pos);
            var sleeve=Part(gun,"Sleeve",Vector3.zero,Vector3.one,0x394845);
            var cuff=Part(gun,"Wrist",Vector3.zero,new(.112f,.106f,.074f),Black);
            var upper=Part(gun,"Upper arm",Vector3.zero,Vector3.one,0x303C3D);
            var arm=palm.gameObject.AddComponent<RangeArm>();
            arm.Bind(side,sleeve,cuff,upper);
            Part(palm,"Glove",Vector3.zero,new(.081f,.093f,.111f),Ink,false,PrimitiveType.Sphere);
            Part(palm,"Guard",new(.032f*side,0,0),new(.026f,.061f,.063f),Steel);
            Part(palm,"Stripe",new(.046f*side,.011f,0),new(.003f,.009f,.052f),accent);
            for(int i=0;i<4;i++)
            {
                var finger=left?new Vector3(.046f,-.016f,-.034f+i*.024f):new Vector3(-.038f,.04f-i*.023f,.032f);
                Part(palm,"Finger",finger,new(.086f,.025f,.025f),Black,false,PrimitiveType.Sphere);
            }
            Part(palm,"Thumb",new(-.01f*side,.041f,-.018f),new(.029f,.033f,.073f),Ink,false,PrimitiveType.Sphere);
        }

        public static AudioClip Shot(bool heavy)
        {
            const int rate=24000;
            var samples=new float[heavy?12500:6700];
            var random=new System.Random(heavy?13:18);
            float noise=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                float white=(float)random.NextDouble()*2-1;
                noise=Mathf.Lerp(noise,white,heavy?.17f:.32f);
                samples[i]=(float)System.Math.Tanh(white*Mathf.Exp(-95*t)+
                    (noise*2+Mathf.Sin((heavy?350:570)*t+15*(1-Mathf.Exp(-65*t)))*.55f)*Mathf.Exp(-(heavy?13:24)*t));
            }
            var clip=AudioClip.Create("Range shot",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        public void Dispose()
        {
            foreach(var m in palette.Values) Object.Destroy(m);
        }
    }
}
