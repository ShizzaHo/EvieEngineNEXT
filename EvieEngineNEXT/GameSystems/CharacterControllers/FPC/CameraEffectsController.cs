using UnityEngine;

public class CameraEffectsController : MonoBehaviour
{
    private CameraEffect[] effects;

    public Vector3 FinalPositionOffset { get; private set; }
    public Vector3 FinalRotationOffset { get; private set; }

    public void Initialize(FPCCamera cameraController)
    {
        effects = GetComponents<CameraEffect>();

        foreach (CameraEffect effect in effects)
        {
            effect.Initialize(cameraController);
        }
    }

    public void Tick()
    {
        FinalPositionOffset = Vector3.zero;
        FinalRotationOffset = Vector3.zero;

        foreach (CameraEffect effect in effects)
        {
            if (!effect.enabled)
                continue;

            bool canRun = effect.CanRun();

            // one-shot эффекты сами живут
            if (effect.IsOneShot || canRun)
            {
                effect.Tick();
            }
            else
            {
                effect.ResetEffect();
            }

            FinalPositionOffset +=
                effect.PositionOffset;

            FinalRotationOffset +=
                effect.RotationOffset;
        }
    }
}