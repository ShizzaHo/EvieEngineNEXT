
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

[Serializable]
public class AudioMixerParameter
{
    [Header("Identification")]
    public string id;
    public string displayName;

    [Header("AudioMixer")]
    public string exposedParameter;

    [Header("PlayerPrefs")]
    public string playerPrefsKey;

    [Range(0f, 100f)]
    public float defaultPercent = 100f;

    [Header("Decibels")]
    public float minDb = -80f;
    public float maxDb = 0f;

    [Tooltip("Volume curve exponent. Higher values attenuate more quickly.")]
    [Min(0.01f)]
    public float response = 1f;
}

[DefaultExecutionOrder(-8000)]
public class AudioSettingsManager : MonoBehaviour
{
    public static AudioSettingsManager Instance { get; private set; }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Parameters")]
    [SerializeField] private List<AudioMixerParameter> parameters = new();

    [Header("Saving")]
    [SerializeField] private bool saveImmediately = false;

    private readonly Dictionary<string, AudioMixerParameter> parameterMap = new();
    private readonly Dictionary<string, float> currentVolumes = new();

    public IReadOnlyList<AudioMixerParameter> Parameters => parameters;

    public AudioMixer Mixer => audioMixer;
    public event Action<string, float> VolumeChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null || FindAnyObjectByType<AudioSettingsManager>() != null) return;
        var prefab = Resources.Load<GameObject>("EENEXT/AudioSettingsManager");
        if (prefab != null) Instantiate(prefab);
        else Debug.LogError("Missing Resources/EENEXT/AudioSettingsManager.");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeParameters();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {

        ApplyAll();
    }

    private void InitializeParameters()
    {
        parameterMap.Clear();
        currentVolumes.Clear();

        foreach (AudioMixerParameter parameter in parameters)
        {
            if (parameter == null || string.IsNullOrEmpty(parameter.id))
                continue;

            if (parameterMap.ContainsKey(parameter.id))
            {
                Debug.LogWarning($"Duplicate audio parameter ID: {parameter.id}");
                continue;
            }

            parameterMap.Add(parameter.id, parameter);

            string prefsKey = GetPrefsKey(parameter);

            float volume = PlayerPrefs.GetFloat(
                prefsKey,
                parameter.defaultPercent
            );

            volume = Mathf.Clamp(volume, 0f, 100f);

            currentVolumes.Add(parameter.id, volume);
        }
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(ApplySettingsAfterSceneLoad());
    }

    private IEnumerator ApplySettingsAfterSceneLoad()
    {

        yield return null;

        ApplyAll();
    }

    public void SetVolume(string id, float percent)
    {
        SetVolume(id, percent, saveImmediately);
    }

    public void SetVolume(string id, float percent, bool saveNow)
    {
        if (!parameterMap.TryGetValue(id, out AudioMixerParameter parameter))
        {
            Debug.LogWarning($"Audio parameter not found: {id}");
            return;
        }

        percent = Mathf.Clamp(percent, 0f, 100f);

        currentVolumes[id] = percent;

        ApplyParameter(parameter, percent);

        VolumeChanged?.Invoke(id, percent);
        if (saveNow)
            Save();
    }

    public float GetVolume(string id)
    {
        if (currentVolumes.TryGetValue(id, out float volume))
            return volume;

        return 0f;
    }

    public bool TryGetVolume(string id, out float volume)
    {
        return currentVolumes.TryGetValue(id, out volume);
    }

    private void ApplyAll()
    {
        foreach (AudioMixerParameter parameter in parameters)
        {
            if (parameter == null)
                continue;

            if (currentVolumes.TryGetValue(parameter.id, out float volume))
            {
                ApplyParameter(parameter, volume);
            }
        }
    }

    private void ApplyParameter(AudioMixerParameter parameter, float percent)
    {
        if (audioMixer == null)
        {
            Debug.LogError("AudioSettingsManager: AudioMixer is not assigned!");
            return;
        }

        if (string.IsNullOrEmpty(parameter.exposedParameter))
        {
            Debug.LogError($"Exposed Parameter is empty: {parameter.id}");
            return;
        }

        float decibels;

        if (percent <= 0f)
        {
            decibels = parameter.minDb;
        }
        else
        {
            float normalized = percent / 100f;
            float response = Mathf.Max(0.01f, parameter.response);

            decibels = parameter.maxDb +
                       20f * Mathf.Log10(
                           Mathf.Pow(normalized, response)
                       );

            decibels = Mathf.Clamp(
                decibels,
                parameter.minDb,
                parameter.maxDb
            );
        }

        bool success = audioMixer.SetFloat(
            parameter.exposedParameter,
            decibels
        );

        if (!success)
        {
            Debug.LogError(
                $"AudioMixer.SetFloat failed: {parameter.exposedParameter}"
            );
        }
    }

    public void ResetToDefaults()
    {
        foreach (AudioMixerParameter parameter in parameters)
        {
            if (parameter == null)
                continue;

            SetVolume(parameter.id, parameter.defaultPercent);
        }

        Save();
    }

    public void Save()
    {
        foreach (AudioMixerParameter parameter in parameters)
        {
            if (parameter == null)
                continue;

            if (currentVolumes.TryGetValue(parameter.id, out float volume))
            {
                PlayerPrefs.SetFloat(GetPrefsKey(parameter), volume);
            }
        }

        PlayerPrefs.Save();
    }

    private string GetPrefsKey(AudioMixerParameter parameter)
    {
        return string.IsNullOrEmpty(parameter.playerPrefsKey)
            ? parameter.id
            : parameter.playerPrefsKey;
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            Save();
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}

