using System;
using UnityEngine;

namespace EvieShooterCore
{
    // Prefab coordinates: receiver at origin, muzzle toward +Z, sights 85 mm above receiver.
    [DefaultExecutionOrder(80)]
    public sealed class HandsView : MonoBehaviour
    {
        public WeaponSystem weapons;
        public ShooterMotor motor;
        public FPCCamera look;
        public AudioSource effects;
        public Func<WeaponSpec, Transform, GameObject> BuildFallback;
        public Func<WeaponSpec, AudioClip> SoundFallback;
        private Transform pivot, support, magazine, flash, slide;
        private Vector3 supportRest, magazineRest, slideRest;
        private GameObject model;
        private float aim, recoil, stride, sprint, flashUntil, normalFov;
        private Vector2 sway;

        private void Start()
        {
            pivot = new GameObject("Viewmodel pivot").transform;
            pivot.SetParent(transform, false);
            normalFov = look.BaseFOV;
            weapons.Switched += Show;
            weapons.Fired += Shot;
            Show(weapons.Current);
        }

        private void OnDestroy()
        {
            if (weapons)
            {
                weapons.Switched -= Show;
                weapons.Fired -= Shot;
            }
            if (look && normalFov > 0) look.SetFOV(normalFov);
            if (pivot) Destroy(pivot.gameObject);
        }

        private void Show(StackEntry entry)
        {
            if (model) Destroy(model);
            model = null;
            aim = recoil = 0;
            look.SetFOV(normalFov);
            if (entry == null) return;
            var w = entry.Weapon;
            model = w.viewPrefab ? Instantiate(w.viewPrefab, pivot) : BuildFallback?.Invoke(w, pivot);
            if (!model) return;
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = gameObject.layer;
            support = model.transform.Find("Support");
            magazine = model.transform.Find("Magazine");
            slide = model.transform.Find("Slide");
            flash = model.transform.Find("Flash");
            if (flash) flash.gameObject.SetActive(false);
            if (support) supportRest = support.localPosition;
            if (magazine) magazineRest = magazine.localPosition;
            if (slide) slideRest = slide.localPosition;
        }

        private void Shot(WeaponSpec spec)
        {
            flashUntil = Time.time + .045f;
            recoil = Mathf.Min(1.6f, recoil + spec.recoil);
            float kick = spec.recoil * (weapons.Aiming ? .6f : 1);
            look.SetRotation(look.Yaw + UnityEngine.Random.Range(-.24f,.24f) * kick, look.Pitch - kick);
            var clip = spec.shotSound ? spec.shotSound : SoundFallback?.Invoke(spec);
            if (effects && clip) effects.PlayOneShot(clip, .6f);
        }

        private void LateUpdate()
        {
            if (!model) return;
            float dt = Time.deltaTime;
            float blend = 1 - Mathf.Exp(-16 * dt);
            aim = Mathf.Lerp(aim, weapons.Aiming ? 1 : 0, blend);
            sprint = Mathf.Lerp(sprint, motor.IsSprinting ? 1 : 0, blend);
            recoil *= Mathf.Exp(-14 * dt);
            float speed = Mathf.Clamp01(motor.RelativeVelocity.magnitude / 6);
            stride += speed * 12 * dt;
            sway = Vector2.Lerp(sway, new Vector2(Mathf.Clamp(look.YawSpeed * -.000038f,-.015f,.015f),
                Mathf.Sin(Time.time * 2) * .0025f), blend);
            float reload = Mathf.Sin(weapons.ReloadProgress * Mathf.PI);
            float draw = 1 - Mathf.SmoothStep(0, 1, weapons.DrawProgress);
            Vector3 bob = new(sway.x + .012f * speed * Mathf.Sin(stride),
                sway.y + .009f * speed * Mathf.Cos(2 * stride), 0);
            pivot.localPosition = Vector3.Lerp(new Vector3(.182f,-.184f,.395f) + bob,
                new Vector3(0,-.085f,.34f), aim)
                + new Vector3(-.055f * reload,-.34f * draw - .05f * sprint,-.065f * recoil);
            pivot.localRotation = Quaternion.Euler(32 * draw - 6 * recoil - 16 * reload + 12 * sprint,
                -6 * (1-aim) - 25 * sprint + 12 * reload, -30 * reload + 13 * sprint);
            look.SetFOV(Mathf.Lerp(normalFov, weapons.Current.Weapon.aimFov, aim));
            if (weapons.Current.Weapon.melee)
                pivot.localRotation *= Quaternion.Euler(35 * recoil, -25 * recoil, 0);
            if (flash) flash.gameObject.SetActive(Time.time < flashUntil);
            if (support) support.localPosition = supportRest + new Vector3(.015f,-.065f,-.17f) * Mathf.SmoothStep(0,1,Mathf.Min(1, reload*2.7f))
                - Vector3.up * (.25f * reload * reload)
                - Vector3.forward * (weapons.Current.Weapon.pellets > 1 ? recoil * .07f : 0);
            if (magazine) magazine.localPosition = magazineRest - Vector3.up * (.25f * reload * reload);
            if (slide) slide.localPosition = slideRest - Vector3.forward * recoil * .045f;
        }
    }
}
