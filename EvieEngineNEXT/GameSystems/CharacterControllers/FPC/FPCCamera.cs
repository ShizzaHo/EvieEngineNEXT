using UnityEngine;

public class FPCCamera : MonoBehaviour
{
    [Header("Якорь к FPC Controller")]
    public bool pinToAnchor = true;
    public Transform anchorPosition;

    [Header("Настройки камеры")]
    public float sensitivity = 2f;
    public float smoothSpeed = 40f;
    public float minPitch = -85f;
    public float maxPitch = 85f;

    private float yaw;
    private float pitch;

    private float currentYaw;
    private float currentPitch;

    private float yawVelocity;
    private float pitchVelocity;

    private CameraEffectsController effectsController;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;

        yaw = angles.y;
        pitch = angles.x;

        currentYaw = yaw;
        currentPitch = pitch;

        effectsController =
            GetComponent<CameraEffectsController>();

        if (effectsController != null)
        {
            effectsController.Initialize(this);
        }
    }

    private void Update()
    {
        CameraRotation();
    }

    private void CameraRotation()
    {
        float mouseX =
            Input.GetAxisRaw("Mouse X") *
            sensitivity;

        float mouseY =
            Input.GetAxisRaw("Mouse Y") *
            sensitivity;

        yaw += mouseX;
        pitch -= mouseY;

        pitch = Mathf.Clamp(
            pitch,
            minPitch,
            maxPitch
        );

        currentYaw = Mathf.SmoothDampAngle(
            currentYaw,
            yaw,
            ref yawVelocity,
            1f / smoothSpeed
        );

        currentPitch = Mathf.SmoothDampAngle(
            currentPitch,
            pitch,
            ref pitchVelocity,
            1f / smoothSpeed
        );

        Vector3 rotationOffset = Vector3.zero;
        Vector3 positionOffset = Vector3.zero;

        // Обновляем эффекты
        if (effectsController != null)
        {
            effectsController.Tick();

            rotationOffset =
                effectsController.FinalRotationOffset;

            positionOffset =
                effectsController.FinalPositionOffset;
        }

        // Поворот камеры
        transform.rotation =
            Quaternion.Euler(
                currentPitch,
                currentYaw,
                0f
            ) *
            Quaternion.Euler(rotationOffset);

        // Привязка к якорю + offsets
        if (pinToAnchor &&
            anchorPosition != null)
        {
            transform.position =
                anchorPosition.position +
                positionOffset;
        }
    }
}