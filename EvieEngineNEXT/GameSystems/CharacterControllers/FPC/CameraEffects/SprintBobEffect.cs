using UnityEngine;

public class SprintBobEffect : CameraEffect
{
    [Header("Sprint")]
    public float bobSpeed = 20f;
    public float verticalAmount = 0.1f;
    public float horizontalAmount = 0.05f;

    [Header("Tilt")]
    public float rollAmount = 5f;

    [Header("Smooth")]
    public float fadeSpeed = 5f;
    public float smoothSpeed = 10f;

    private float bobTimer;
    private float effectWeight;

    public override bool CanRun()
    {
        bool moving =
            Input.GetAxisRaw("Horizontal") != 0 ||
            Input.GetAxisRaw("Vertical") != 0;

        bool sprinting =
            Input.GetKey(KeyCode.LeftShift);

        return moving && sprinting;
    }

    public override void Tick()
    {
        // Плавное включение
        effectWeight = Mathf.Lerp(
            effectWeight,
            1f,
            fadeSpeed * Time.deltaTime
        );

        bobTimer +=
            Time.deltaTime *
            bobSpeed;

        float verticalBob =
            Mathf.Sin(bobTimer) *
            verticalAmount *
            effectWeight;

        float horizontalBob =
            Mathf.Sin(bobTimer * 0.5f) *
            horizontalAmount *
            effectWeight;

        float roll =
            Mathf.Sin(bobTimer * 0.5f) *
            rollAmount *
            effectWeight;

        Vector3 targetPosition =
            new Vector3(
                horizontalBob,
                verticalBob,
                0f
            );

        Vector3 targetRotation =
            new Vector3(
                0f,
                0f,
                roll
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
    }

    public override void ResetEffect()
    {
        effectWeight = Mathf.Lerp(
            effectWeight,
            0f,
            fadeSpeed * Time.deltaTime
        );

        PositionOffset =
            Vector3.Lerp(
                PositionOffset,
                Vector3.zero,
                smoothSpeed * Time.deltaTime
            );

        RotationOffset =
            Vector3.Lerp(
                RotationOffset,
                Vector3.zero,
                smoothSpeed * Time.deltaTime
            );
    }
}