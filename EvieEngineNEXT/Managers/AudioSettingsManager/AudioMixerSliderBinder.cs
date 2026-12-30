using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioMixerSliderBinder : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string parameterId;
    [SerializeField] private Slider targetSlider;
    [SerializeField] private TMP_Text valueText;

    private AudioSettingsManager audioManager;

    private void Awake()
    {
        if (targetSlider == null)
            targetSlider = GetComponent<Slider>();
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(parameterId))
            Initialize(parameterId);
    }

    public void Initialize(string id)
    {
        if (audioManager != null) audioManager.VolumeChanged -= Refresh;
        parameterId = id;
        audioManager = AudioSettingsManager.Instance;

        if (audioManager == null)
        {
            Debug.LogError("AudioSettingsManager not found!");
            return;
        }

        if (targetSlider == null)
        {
            Debug.LogError("Slider not assigned!");
            return;
        }

        if (!audioManager.TryGetVolume(parameterId, out float volume))
        {
            Debug.LogWarning($"Audio parameter not found: {parameterId}");
            return;
        }

        audioManager.VolumeChanged += Refresh;
        targetSlider.minValue = 0f;
        targetSlider.maxValue = 100f;

        targetSlider.SetValueWithoutNotify(volume);
        UpdateValueText(volume);

        targetSlider.onValueChanged.RemoveListener(OnSliderChanged);
        targetSlider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnSliderChanged(float value)
    {
        UpdateValueText(value);

        if (audioManager != null)
            audioManager.SetVolume(parameterId, value);
    }

    private void UpdateValueText(float value)
    {
        if (valueText != null)
            valueText.text = $"{Mathf.RoundToInt(value)}%";
    }

    private void Refresh(string id, float value)
    {
        if (id != parameterId || !targetSlider) return;
        targetSlider.SetValueWithoutNotify(value);
        UpdateValueText(value);
    }

    private void OnDestroy()
    {
        if (audioManager != null) audioManager.VolumeChanged -= Refresh;
        if (targetSlider != null)
            targetSlider.onValueChanged.RemoveListener(OnSliderChanged);
    }
}
