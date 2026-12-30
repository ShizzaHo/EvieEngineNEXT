using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private GameObject settingPrefab;
    [Tooltip("Optional Unity Localization table. Leave empty for built-in RU/EN labels.")]
    [SerializeField] private string localizationTable = "";
    [SerializeField] private string nameObject = "Name";

    private readonly List<GameObject> rows = new();
    private Coroutine generationCoroutine;

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += Refresh;
        Refresh(null);
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= Refresh;
        ClearRows();
    }

    private void ClearRows()
    {
        if (generationCoroutine != null) StopCoroutine(generationCoroutine);
        generationCoroutine = null;
        foreach (var row in rows)
            if (row) Destroy(row);
        rows.Clear();
    }

    private void Refresh(Locale locale)
    {
        ClearRows();
        generationCoroutine = StartCoroutine(GenerateSettings());
    }

    private IEnumerator GenerateSettings()
    {
        yield return null;
        var manager = AudioSettingsManager.Instance;
        if (!settingPrefab) settingPrefab = Resources.Load<GameObject>("EENEXT/AudioSlider");
        if (!manager || !settingPrefab)
        {
            Debug.LogError("AudioSettingsUI requires a manager and an AudioSlider prefab.", this);
            yield break;
        }

        if (!container) container = transform;
        if (!container.TryGetComponent<LayoutGroup>(out _))
        {
            var layout = container.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;
            layout.spacing = 12f;
        }

        yield return LocalizationSettings.InitializationOperation;
        var locale = LocalizationSettings.SelectedLocale;
        bool ru = locale ? locale.Identifier.Code.StartsWith("ru") :
            Application.systemLanguage == SystemLanguage.Russian;

        foreach (var parameter in manager.Parameters)
        {
            if (parameter == null) continue;
            var row = Instantiate(settingPrefab, container);
            rows.Add(row);
            var binder = row.GetComponentInChildren<AudioMixerSliderBinder>(true);
            if (binder) binder.Initialize(parameter.id);
            else Debug.LogError("AudioSlider has no AudioMixerSliderBinder.", row);

            foreach (var label in row.GetComponentsInChildren<TMP_Text>(true))
            {
                if (label.name != nameObject) continue;
                label.text = Label(parameter.displayName, ru);
                if (locale && !string.IsNullOrWhiteSpace(localizationTable))
                {
                    var op = LocalizationSettings.StringDatabase.GetLocalizedStringAsync(
                        localizationTable, parameter.displayName);
                    yield return op;
                    if (label && op.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                        label.text = op.Result;
                }
                break;
            }
        }
        generationCoroutine = null;
    }

    private static string Label(string key, bool ru) => key switch
    {
        "Master" => ru ? "Общая громкость" : "Master volume",
        "Ambient" => ru ? "Эмбиент" : "Ambience",
        "Music" => ru ? "Музыка" : "Music",
        "SFX" => ru ? "Звуковые эффекты" : "Sound effects",
        "UI" => ru ? "Интерфейс" : "Interface",
        "TypeWriter" => ru ? "Эффект печатной машинки" : "Typewriter effect",
        _ => key
    };
}
