using UnityEngine;

public abstract class CameraEffect : MonoBehaviour
{
    [HideInInspector]
    public FPCCamera cameraController;

    public Vector3 PositionOffset { get; protected set; }
    public Vector3 RotationOffset { get; protected set; }

    public virtual bool IsOneShot => false;

    public virtual void Initialize(FPCCamera cameraController)
    {
        this.cameraController = cameraController;
    }

    public abstract bool CanRun();
    public abstract void Tick();

    public virtual void ResetEffect()
    {
        PositionOffset = Vector3.zero;
        RotationOffset = Vector3.zero;
    }
}