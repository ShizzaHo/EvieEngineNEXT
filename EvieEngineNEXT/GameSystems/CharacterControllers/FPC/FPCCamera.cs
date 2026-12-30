using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class FPCCamera : MonoBehaviour
{
    [Header("Доступ на сцене")]
    [Tooltip("Первый активный компонент с этим флажком доступен через FPCCamera.Instance.")]
    public bool useSingleton;

    private static readonly List<FPCCamera> active = new List<FPCCamera>();
    public static FPCCamera Instance => active.Find(item => item && item.useSingleton && item.isActiveAndEnabled);

    [Header("Привязка")]
    public bool pinToAnchor = true;
    public Transform anchorPosition;
    public FPCController player;

    [Header("Обзор")]
    [Min(0)] public float sensitivity = 2f;
    [Min(0)] public float smoothSpeed = 40f;
    [Range(-89, 89)] public float minPitch = -85f;
    [Range(-89, 89)] public float maxPitch = 85f;
    public bool invertY;
    public bool lockCursor = true;

    public Camera outputCamera;
    [SerializeField] private List<FPCAnimation> animations = FPCAnimation.Defaults();
    public IReadOnlyList<FPCAnimation> Animations => animations;
    public float Yaw { get; private set; }
    public float Pitch => pitch;
    public bool LookEnabled { get; private set; } = true;
    public float BaseFOV { get; private set; }
    public float YawSpeed { get; private set; }
    public virtual bool HasControl => isActiveAndEnabled && Application.isFocused &&
                              (!lockCursor || Cursor.lockState == CursorLockMode.Locked);

    private float pitch, targetPitch, targetYaw;
    private float originalFov;
    private Camera initializedCamera;
    private Vector3 lastOffset;
    private CursorLockMode previousLock;
    private bool previousVisible, ownsCursor;

    public void EnableLook() => LookEnabled = true;
    public void DisableLook()
    {
        LookEnabled = false;
        targetYaw = Yaw;
        targetPitch = pitch;
        YawSpeed = 0;
    }

    public void SetRotation(float yaw, float verticalAngle)
    {
        Yaw = targetYaw = Mathf.Repeat(yaw, 360f);
        pitch = targetPitch = ClampPitch(Mathf.DeltaAngle(0, verticalAngle));
        YawSpeed = 0;
        transform.rotation = Quaternion.Euler(pitch, Yaw, 0);
    }

    public void LookAt(Transform target)
    {
        if (target) LookAt(target.position);
    }

    public void LookAt(Vector3 point)
    {
        var direction = point - (pinToAnchor && anchorPosition ? AnchorPosition : transform.position);
        if (direction.sqrMagnitude < .000001f) return;
        float yaw = direction.x == 0 && direction.z == 0 ? Yaw :
            Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        SetRotation(yaw, -Mathf.Asin(Mathf.Clamp(direction.normalized.y, -1, 1)) * Mathf.Rad2Deg);
    }

    private void BindCamera()
    {
        if (!outputCamera) outputCamera = GetComponentInChildren<Camera>(true);
        if (!outputCamera || initializedCamera == outputCamera) return;
        if (initializedCamera) initializedCamera.fieldOfView = originalFov;
        initializedCamera = outputCamera;
        originalFov = BaseFOV = outputCamera.fieldOfView;
    }

    public void SetFOV(float degrees)
    {
        BindCamera();
        BaseFOV = Mathf.Clamp(degrees, 1, 179);
        if (outputCamera) outputCamera.fieldOfView = BaseFOV;
    }

    public void ResetFOV()
    {
        BindCamera();
        SetFOV(originalFov);
    }

    public FPCAnimation AddEffect(FPCAnimationType type)
    {
        var effect = FPCAnimation.Create(type);
        animations.Add(effect);
        return effect;
    }

    public bool RemoveEffect(FPCAnimation effect) => animations.Remove(effect);

    public void Shake(float strength = 1f, float duration = .3f)
    {
        foreach (var effect in animations)
            if (effect.enabled && effect.type == FPCAnimationType.Shake) effect.Shake(strength, duration);
    }

    protected virtual void OnEnable()
    {
        active.Add(this);
        if (!player && anchorPosition) player = anchorPosition.GetComponentInParent<FPCController>();
        BindCamera();

        var angles = transform.eulerAngles;
        Yaw = targetYaw = angles.y;
        pitch = targetPitch = ClampPitch(Mathf.DeltaAngle(0, angles.x));
        YawSpeed = 0;
        if (lockCursor) CaptureCursor();
    }

    private void CaptureCursor()
    {
        if (!ownsCursor)
        {
            previousLock = Cursor.lockState;
            previousVisible = Cursor.visible;
            ownsCursor = true;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    protected virtual void OnDisable()
    {
        active.Remove(this);
        if (initializedCamera) initializedCamera.fieldOfView = originalFov;
        transform.position -= lastOffset;
        lastOffset = Vector3.zero;
        transform.rotation = Quaternion.Euler(pitch, Yaw, 0);
        foreach (var effect in animations) effect.Reset();
        if (!ownsCursor) return;
        Cursor.lockState = previousLock;
        Cursor.visible = previousVisible;
        ownsCursor = false;
    }

    private float ClampPitch(float angle) =>
        Mathf.Clamp(angle, Mathf.Min(minPitch, maxPitch), Mathf.Max(minPitch, maxPitch));

    protected virtual Vector2 ReadLookInput() =>
        new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * sensitivity;

    protected virtual void Update()
    {
        YawSpeed = 0;
        float dt = Time.deltaTime;
        if (!LookEnabled || !HasControl || dt <= 0) return;

        var delta = ReadLookInput();
        targetYaw = Mathf.Repeat(targetYaw + delta.x, 360f);
        targetPitch = ClampPitch(targetPitch + (invertY ? delta.y : -delta.y));

        float blend = smoothSpeed > 0 ? 1f - Mathf.Exp(-smoothSpeed * dt) : 1f;
        float step = Mathf.DeltaAngle(Yaw, targetYaw) * blend;
        Yaw = Mathf.Repeat(Yaw + step, 360f);
        YawSpeed = step / dt;
        pitch = Mathf.Lerp(pitch, targetPitch, blend);
    }

    protected virtual Vector3 AnchorPosition =>
        anchorPosition.position + Vector3.up * (player ? player.CameraHeightOffset : 0f);

    protected virtual void LateUpdate()
    {
        Vector3 offset = Vector3.zero, angles = Vector3.zero;
        float zoom = 0;
        foreach (var effect in animations)
            effect.Evaluate(this, Time.deltaTime, ref offset, ref angles, ref zoom);

        var origin = pinToAnchor && anchorPosition ? AnchorPosition : transform.position - lastOffset;
        lastOffset = Quaternion.Euler(0, Yaw, 0) * offset;
        var rotation = Quaternion.Euler(pitch, Yaw, 0) * Quaternion.Euler(angles);
        transform.SetPositionAndRotation(origin + lastOffset, rotation);
        if (outputCamera != initializedCamera) BindCamera();
        if (outputCamera) outputCamera.fieldOfView = Mathf.Clamp(BaseFOV + zoom, 1, 179);
    }
}
