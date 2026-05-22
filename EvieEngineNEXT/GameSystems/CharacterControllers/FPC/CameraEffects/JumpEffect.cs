using UnityEngine;

public class JumpEffect : CameraEffect
{
    public override bool IsOneShot => true;
    private float lastHandledJumpTime;

    [Header("References")]
    public FPCController fpc;

    [Header("Jump")]
    public float duration = 0.3f;
    public float amplitude = 0.08f;
    public float rotationAmplitude = 5f;

    [Header("Smooth")]
    public float smoothSpeed = 12f;

    private float elapsed;
    private bool isPlaying;

    public override bool CanRun()
    {
        if (fpc == null)
            return false;

        // Новый прыжок
        if (fpc.LastJumpTime > lastHandledJumpTime)
        {
            lastHandledJumpTime =
                fpc.LastJumpTime;

            elapsed = 0f;
            isPlaying = true;
        }

        return isPlaying;
    }

    public override void Tick()
    {
        if (!isPlaying)
            return;

        elapsed += Time.deltaTime;

        float t =
            Mathf.Clamp01(
                elapsed / duration
            );

        float bounce =
            Mathf.Sin(
                t * Mathf.PI * 1.5f
            ) *
            (1f - t);

        Vector3 targetPosition =
            new Vector3(
                0f,
                -amplitude * bounce,
                0f
            );

        Vector3 targetRotation =
            new Vector3(
                -rotationAmplitude * bounce,
                0f,
                0f
            );

        PositionOffset =
            Vector3.Lerp(
                PositionOffset,
                targetPosition,
                smoothSpeed * Time.deltaTime
            );

        RotationOffset =
            Vector3.Lerp(
                RotationOffset,
                targetRotation,
                smoothSpeed * Time.deltaTime
            );

        if (t >= 1f)
        {
            isPlaying = false;
            ResetEffect();
        }
    }

    public override void ResetEffect()
    {
        PositionOffset = Vector3.zero;
        RotationOffset = Vector3.zero;
    }
}