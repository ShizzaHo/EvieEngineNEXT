using UnityEngine;

namespace EvieEngineNEXT.Managers
{
    [DefaultExecutionOrder(-9000), DisallowMultipleComponent]
    [AddComponentMenu("Evie Engine NEXT/State Manager")]
    public sealed class StateManager : MonoBehaviour
    {
        private static StateManager instance;
        [SerializeField] private GameState initialState = GameState.Gameplay;
        [SerializeField] private bool freezeOnPause = true;
        private float? savedScale;

        public GameStateFlow Flow { get; private set; }
        public static GameStateFlow Game => Instance.Flow;

        // Access from the main thread in Play Mode. Place on a dedicated root
        // in the first scene only when non-default startup settings are needed.
        public static StateManager Instance
        {
            get
            {
                if (!Application.isPlaying)
                    throw new System.InvalidOperationException("StateManager requires Play Mode.");
                if (!instance)
                {
                    var existing = FindAnyObjectByType<StateManager>();
                    if (existing) existing.Initialize();
                    else new GameObject("StateManager").AddComponent<StateManager>();
                }
                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => instance = null;

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (instance == this) return;
            if (instance)
            {
                Destroy(this);
                return;
            }

            instance = this;
            if (!transform.parent) DontDestroyOnLoad(gameObject);
            else Debug.LogWarning("StateManager must be a root to persist across scenes.", this);

            if (!GameStateFlow.IsMode(initialState))
            {
                Debug.LogWarning("Invalid initial state. Starting in Gameplay.", this);
                initialState = GameState.Gameplay;
            }

            Flow = new GameStateFlow(initialState);
            Flow.Changed += ApplyPause;
        }

        private void ApplyPause(StateChange change)
        {
            if (!Flow.IsPaused || !freezeOnPause) RestoreTime();
            else if (!savedScale.HasValue)
            {
                savedScale = Time.timeScale;
                Time.timeScale = 0f;
            }
        }

        private void RestoreTime()
        {
            if (savedScale.HasValue && Time.timeScale == 0f)
                Time.timeScale = savedScale.Value;
            savedScale = null;
        }

        private void OnDestroy()
        {
            if (instance != this) return;
            Flow.Changed -= ApplyPause;
            RestoreTime();
            instance = null;
        }
    }
}

