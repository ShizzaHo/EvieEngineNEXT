using UnityEngine;
using static EvieShooterCore.Demo.RangeArt;

namespace EvieShooterCore.Demo
{
    public sealed class RangeTarget : MonoBehaviour, IDamageable
    {
        public float travel;
        public System.Action Down;
        private Vector3 origin;
        private float hp = 60, respawn, hit;
        private Renderer plate;
        private Material normal, lit;
        private Collider body;

        internal void Init(RangeArt art, float distance)
        {
            origin = transform.localPosition;
            travel = distance;
            body = gameObject.AddComponent<BoxCollider>();
            ((BoxCollider)body).size = new Vector3(1.25f,1.95f,.25f);
            plate = art.Part(transform,"Plate",Vector3.zero,new(1.22f,1.9f,.16f),Ink).GetComponent<Renderer>();
            normal = plate.sharedMaterial;
            lit = art.Paint(Ice);
            for (int i=0;i<4;i++)
            {
                float width = 1.05f - i*.25f;
                art.Part(transform,"Ring",new(0,.14f,-.09f-.012f*i),new(width,.008f,width),
                    i%2==0?White:Orange,false,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
            }
            art.Part(transform,"Indicator",new(0,-.7f,-.09f),new(.84f,.07f,.02f),Ice);
        }

        public void TakeDamage(float amount)
        {
            if (hp <= 0) return;
            hp -= amount;
            hit = Time.time + .075f;
            if (hp > 0) return;
            body.enabled = false;
            respawn = Time.time + 2.4f;
            Down?.Invoke();
        }

        void Update()
        {
            if (hp <= 0 && Time.time >= respawn) { hp = 60; body.enabled = true; }
            plate.sharedMaterial = Time.time < hit ? lit : normal;
            var dest = origin + Vector3.right * (travel * Mathf.Sin(Time.time*1.35f + origin.z));
            transform.localPosition = dest + Vector3.down * (hp <= 0 ? 3 : 0);
        }
    }
}
