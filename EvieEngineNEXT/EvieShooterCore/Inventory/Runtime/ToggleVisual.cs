using UnityEngine;
using UnityEngine.UI;

namespace EvieShooterCore.Inventory
{
public class ToggleVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image targetImage;

    [Header("Colors")]
    [SerializeField] private Color offColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private Color onColor = new Color(1f, 1f, 1f, 1f);

    private void Awake()
    {
        if (toggle == null)
            toggle = GetComponent<Toggle>();

        if (toggle == null)
            return;

        toggle.onValueChanged.AddListener(UpdateColor);

        UpdateColor(toggle.isOn);
    }

    private void UpdateColor(bool isOn)
    {
        if (targetImage == null)
            return;

        targetImage.color = isOn
            ? onColor
            : offColor;
    }

    private void OnDestroy()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(UpdateColor);
    }
}
}
