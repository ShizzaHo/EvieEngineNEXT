using System.Threading.Tasks;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasGroup))]
public class SceneTransitionCanvas : MonoBehaviour
{
    public static SceneTransitionCanvas Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.4f;

    private CanvasGroup canvasGroup;
    private LoadingRadial radial;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        radial = GetComponentInChildren<LoadingRadial>(true);
        if (radial) radial.enabled = false;

        DontDestroyOnLoad(gameObject);

        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        Canvas canvas = GetComponent<Canvas>();

        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32767;
        }
    }

    public async Task FadeInAsync()
    {
        if (radial) radial.enabled = true;
        canvasGroup.blocksRaycasts = true;
        await FadeAsync(1f);
    }

    public async Task FadeOutAsync()
    {
        await FadeAsync(0f);
        if (radial) radial.enabled = false;

        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    private async Task FadeAsync(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;

        if (fadeDuration <= 0f)
        {
            canvasGroup.alpha = targetAlpha;
            return;
        }

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            await Task.Yield();
        }

        canvasGroup.alpha = targetAlpha;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
