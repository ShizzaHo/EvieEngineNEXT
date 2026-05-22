using UnityEngine;

public class WalkBobEffect : CameraEffect
{
    [Header("Walk")]
    public float bobSpeed = 15f;
    public float verticalAmount = 0.2f;
    public float horizontalAmount = 0.2f;

    [Header("Tilt")]
    public float rollAmount = 1.5f;

    [Header("Smooth")]
    public float smoothSpeed = 10f;

    private float bobTimer;

    public override bool CanRun()
    {
        bool moving =
            Input.GetAxisRaw("Horizontal") != 0 ||
            Input.GetAxisRaw("Vertical") != 0;

        bool sprinting =
            Input.GetKey(KeyCode.LeftShift);

        // Только ходьба
        return moving && !sprinting;
    }

    public override void Tick()
    {
        bobTimer +=
            Time.deltaTime *
            bobSpeed;

        float verticalBob =
            Mathf.Sin(bobTimer) *
            verticalAmount;

        float horizontalBob =
            Mathf.Cos(bobTimer * 0.5f) *
            horizontalAmount;

        float roll =
            Mathf.Sin(bobTimer * 0.5f) *
            rollAmount;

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