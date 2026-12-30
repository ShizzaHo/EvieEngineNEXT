using System;
using System.Collections.Generic;
using UnityEngine;

public enum FPCAnimationType
{
    Walk, Sprint, Jump, Landing, SprintFOV, Breathing, StrafeTilt, LookTilt, Inertia, Shake, Fall
}

[Serializable]
public sealed class FPCAnimation
{
    public FPCAnimationType type;
    public bool enabled = true;
    [Range(0, 2)] public float weight = 1;
    public Vector3 position;
    public Vector3 rotation;
    public float fov;
    [Min(0)] public float smoothing = 12;
    [Min(0.01f)] public float duration = 0.35f;
    [Min(0.01f)] public float frequency = 1;
    [Min(0.01f)] public float fullStrengthAt = 10;
    public AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);

    [NonSerialized] private float phase, amount, sway, previousSpeed, impulse;
    [NonSerialized] private float shakeTime, shakeDuration, shakeStrength;
    [NonSerialized] private Vector3 noise;

    public static List<FPCAnimation> Defaults()
    {
        var list = new List<FPCAnimation>();
        foreach (FPCAnimationType kind in Enum.GetValues(typeof(FPCAnimationType)))
            list.Add(Create(kind));
        return list;
    }

    public static FPCAnimation Create(FPCAnimationType kind)
    {
        var a = new FPCAnimation { type = kind };
        switch (kind)
        {
            case FPCAnimationType.Walk:
            case FPCAnimationType.Sprint:
                bool fast = kind == FPCAnimationType.Sprint;
                a.frequency = fast ? 1.6f : 1.2f;
                a.position = fast ? new Vector3(.05f,.09f,0) : new Vector3(.035f,.055f,0);
                a.rotation.z = fast ? 2.5f : 1.5f;
                a.curve = Wave();
                break;
            case FPCAnimationType.Breathing:
                a.position.y = .009f;
                a.rotation.x = .18f;
                a.frequency = .24f;
                a.curve = Wave();
                break;
            case FPCAnimationType.Jump:
            case FPCAnimationType.Landing:
                bool land = kind == FPCAnimationType.Landing;
                a.position.y = land ? -.12f : -.055f;
                a.rotation.x = land ? 4 : -2;
                a.smoothing = 24;
                a.curve = new AnimationCurve(new Keyframe(0,0), new Keyframe(.22f,1),
                    new Keyframe(.7f,-.15f), new Keyframe(1,0));
                break;
            case FPCAnimationType.SprintFOV:
                a.fov = 8;
                a.smoothing = 6;
                break;
            case FPCAnimationType.StrafeTilt:
                a.rotation.z = -2;
                break;
            case FPCAnimationType.LookTilt:
                a.fullStrengthAt = 180;
                a.rotation.z = -5;
                a.enabled = false;
                break;
            case FPCAnimationType.Inertia:
                a.position.z = .045f;
                a.rotation.x = 1.8f;
                a.fullStrengthAt = 70;
                break;
            case FPCAnimationType.Shake:
                a.position = Vector3.one * .05f;
                a.rotation = Vector3.one * 2;
                a.frequency = 24;
                a.smoothing = 35;
                a.curve = AnimationCurve.EaseInOut(0,1,1,0);
                break;
            case FPCAnimationType.Fall:
                a.rotation.x = -3;
                a.fov = 4;
                a.fullStrengthAt = 18;
                break;
        }
        return a;
    }

    private static AnimationCurve Wave() => new AnimationCurve(new Keyframe(0,0,6,6),
        new Keyframe(.25f,1), new Keyframe(.5f,0,-6,-6), new Keyframe(.75f,-1), new Keyframe(1,0,6,6));

    public void Reset()
    {
        phase = amount = sway = previousSpeed = impulse = shakeTime = shakeDuration = shakeStrength = 0;
        noise = Vector3.zero;
    }

    public void Shake(float strength, float seconds)
    {
        shakeTime = 0;
        shakeDuration = Mathf.Max(0, seconds);
        shakeStrength = Mathf.Max(0, strength);
    }

    private float Pulse(float elapsed) => elapsed >= 0 && elapsed < duration
        ? curve.Evaluate(elapsed / duration) : 0;

    // Each layer owns its phase and damping. No input polling or component lookups here.
    public void Evaluate(FPCCamera view, float dt, ref Vector3 offset, ref Vector3 angles, ref float zoom)
    {
        var p = view.player;
        if (!enabled || (type != FPCAnimationType.Shake && !p))
        {
            Reset();
            return;
        }
        float target = 0, lateral = 0;
        float scale = Mathf.Max(.001f, fullStrengthAt);
        float blend = smoothing <= 0 ? 1 : 1 - Mathf.Exp(-smoothing * dt);
        switch (type)
        {
            case FPCAnimationType.Walk:
            case FPCAnimationType.Sprint:
            case FPCAnimationType.Breathing:
                bool idle = type == FPCAnimationType.Breathing;
                bool active = idle ? p.IsGrounded && !p.IsMoving && p.RelativeVelocity.sqrMagnitude < .1f
                    : p.IsMoving && p.IsSprinting == (type == FPCAnimationType.Sprint);
                if (active)
                {
                    phase = Mathf.Repeat(phase + frequency * dt, 1);
                    lateral = curve.Evaluate(phase);
                    target = idle ? lateral : curve.Evaluate(Mathf.Repeat(phase * 2, 1));
                }
                break;
            case FPCAnimationType.Jump:
                target = Pulse(Time.time - p.LastJumpTime);
                break;
            case FPCAnimationType.Landing:
                target = Pulse(Time.time - p.LastLandTime) * Mathf.Clamp01(p.LandingSpeed / scale);
                break;
            case FPCAnimationType.SprintFOV:
                phase = Mathf.MoveTowards(phase, p.IsSprinting ? 1 : 0, dt / Mathf.Max(.01f, duration));
                target = curve.Evaluate(phase);
                break;
            case FPCAnimationType.Fall:
                if (!p.IsGrounded) target = curve.Evaluate(Mathf.Clamp01(-p.Velocity.y / scale));
                break;
            case FPCAnimationType.StrafeTilt:
            case FPCAnimationType.LookTilt:
                float signed = type == FPCAnimationType.LookTilt ? view.YawSpeed :
                    Vector3.Dot(p.RelativeVelocity, Quaternion.Euler(0, view.Yaw, 0) * Vector3.right);
                target = Mathf.Sign(signed) * curve.Evaluate(Mathf.Clamp01(Mathf.Abs(signed) / scale));
                break;
            case FPCAnimationType.Inertia:
                float speed = Vector3.ProjectOnPlane(p.RelativeVelocity, Vector3.up).magnitude;
                if (dt > 0) impulse = Mathf.Lerp(impulse, (previousSpeed - speed) / dt, blend);
                previousSpeed = speed;
                if (p.IsGrounded) target = curve.Evaluate(Mathf.Clamp01(impulse / scale));
                break;
            case FPCAnimationType.Shake:
                Vector3 sample = Vector3.zero;
                if (shakeTime < shakeDuration)
                {
                    float t = shakeTime * frequency;
                    sample = new Vector3(Mathf.PerlinNoise(t, .37f), Mathf.PerlinNoise(t, 12.1f),
                        Mathf.PerlinNoise(t, 31.7f)) * 2 - Vector3.one;
                    sample *= shakeStrength * curve.Evaluate(shakeTime / shakeDuration);
                    shakeTime += dt;
                }
                noise = Vector3.Lerp(noise, sample, blend);
                offset += Vector3.Scale(position, noise) * weight;
                angles += Vector3.Scale(rotation, noise) * weight;
                zoom += fov * noise.z * weight;
                return;
        }

        amount = Mathf.Lerp(amount, target, blend);
        bool bob = type == FPCAnimationType.Walk || type == FPCAnimationType.Sprint;
        sway = Mathf.Lerp(sway, bob ? lateral : target, blend);
        offset += Vector3.Scale(position, new Vector3(sway, amount, amount)) * weight;
        angles += Vector3.Scale(rotation, new Vector3(amount, amount, sway)) * weight;
        zoom += fov * amount * weight;
    }
}
