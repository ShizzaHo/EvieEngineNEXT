using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneTransitionManager
{
    private static bool isTransitioning;

    public static bool IsTransitioning => isTransitioning;

    public static void LoadScene(string sceneName)
    {
        _ = LoadSceneAsync(sceneName);
    }

    public static async Task LoadSceneAsync(string sceneName)
    {
        if (isTransitioning)
            return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Scene name is empty!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene {sceneName} not found in Build Settings!");
            return;
        }

        isTransitioning = true;

        SceneTransitionCanvas transitionCanvas =
            SceneTransitionCanvas.Instance;

        bool screenCovered = false;

        try
        {

            if (transitionCanvas == null)
            {
                var prefab = Resources.Load<GameObject>("EENEXT/LoadingCanvas");
                if (!prefab)
                    throw new InvalidOperationException("Missing EENEXT/LoadingCanvas prefab.");
                transitionCanvas = UnityEngine.Object.Instantiate(prefab).GetComponent<SceneTransitionCanvas>();
            }

            screenCovered = true;
            await transitionCanvas.FadeInAsync();

            float delay = UnityEngine.Random.Range(1f, 3f);

            Debug.Log($"Loading delay: {delay:F2} seconds");

            float startTime = Time.realtimeSinceStartup;

            while (Time.realtimeSinceStartup - startTime < delay)
                await Task.Yield();

            AsyncOperation operation = SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single
            );

            if (operation == null)
                throw new Exception($"Failed to load scene: {sceneName}");

            while (!operation.isDone)
                await Task.Yield();

            if (transitionCanvas != null)
            {
                await transitionCanvas.FadeOutAsync();
                screenCovered = false;
            }

            Debug.Log($"Successfully loaded scene: {sceneName}");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);

            if (screenCovered && transitionCanvas != null)
            {
                try
                {
                    await transitionCanvas.FadeOutAsync();
                }
                catch (Exception fadeException)
                {
                    Debug.LogException(fadeException);
                }
            }
        }
        finally
        {
            isTransitioning = false;
        }
    }
}
