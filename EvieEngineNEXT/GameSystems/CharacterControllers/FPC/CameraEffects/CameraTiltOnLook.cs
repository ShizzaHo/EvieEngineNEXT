using UnityEngine;

public class CameraTiltOnLook : CameraEffect
{
    [Header("Tilt")]
    public float maxTilt = 5f;
    public float tiltSensitivity = 0.08f;

    [Header("Smooth")]
    public float smoothSpeed = 8f;

    private float currentTilt;
    private float tiltVelocity;

    private float lastYaw;

    public override bool CanRun()
    {
        return true;
    }

    public override void Tick()
    {
        float currentYaw =
            cameraController.transform.eulerAngles.y;

        float yawDelta =
            Mathf.DeltaAngle(
                lastYaw,
                currentYaw
            ) / Time.deltaTime;

        lastYaw = currentYaw;

        // Наклон в противоположную сторону поворота
        float targetTilt =
            Mathf.Clamp(
                -yawDelta * tiltSensitivity,
                -maxTilt,
                maxTilt
            );

        currentTilt =
            Mathf.SmoothDamp(
                currentTilt,
                targetTilt,
                ref tiltVelocity,
                1f / smoothSpeed
            );

        PositionOffset =
            Vector3.zero;

        RotationOffset =
            new Vector3(
                0f,
                0f,
                currentTilt
            );
    }

    public override void ResetEffect()
    {
        // Никогда не ресетится
    }
}