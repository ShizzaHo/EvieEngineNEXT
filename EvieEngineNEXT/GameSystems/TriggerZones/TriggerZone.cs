using System.Collections.Generic;
using EvieEngineNEXT.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace EvieEngineNEXT.GameSystems.TriggerZones
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Evie Engine NEXT/Trigger Zone")]
    public sealed class TriggerZone : MonoBehaviour
    {
        [Header("Activation")]
        [SerializeField] private bool once;
        [Tooltip("Optional boolean in DataManager. Checked on entry and while waiting inside.")]
        [SerializeField] private string requiredFlag;
        [Tooltip("Seconds between stay events. Zero means every physics step.")]
        [SerializeField, Min(0)] private float stayInterval;

        [Header("Player events")]
        public UnityEvent<GameObject> onEnter = new();
        public UnityEvent<GameObject> onStay = new();
        public UnityEvent<GameObject> onExit = new();

        private sealed class Contact
        {
            public GameObject Player;
            public int Count;
            public double NextTick;
        }

        private readonly Dictionary<Collider, Contact> contacts = new();
        private readonly List<Collider> stale = new();
        private Collider volume;
        public bool HasTriggered { get; private set; }
        public bool IsOccupied => contacts.Count != 0;

        private void Reset()
        {
            if (!TryGetComponent(out Collider shape))
                shape = gameObject.AddComponent<BoxCollider>();
            shape.isTrigger = true;
        }

        private void Awake()
        {
            volume = GetComponent<Collider>();
            if (!volume || !volume.isTrigger || GetComponents<Collider>().Length != 1)
            {
                Debug.LogError("TriggerZone needs one 3D collider with Is Trigger enabled.", this);
                enabled = false;
            }
        }

        // A compound collider belongs to its Rigidbody. No controller or layer bypass.
        private static GameObject PlayerOf(Collider other)
        {
            var body = other.attachedRigidbody;
            var owner = body ? body.gameObject : other.gameObject;
            return owner.CompareTag("Player") ? owner : null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isActiveAndEnabled || !volume || !volume.enabled || contacts.ContainsKey(other)) return;
            var player = PlayerOf(other);
            if (!player) return;

            foreach (var existing in contacts.Values)
            {
                if (existing.Player != player) continue;
                existing.Count++;
                contacts.Add(other, existing);
                return;
            }

            if (once && HasTriggered) return;
            if (!string.IsNullOrEmpty(requiredFlag) &&
                (!DataManager.Instance || !DataManager.Instance.TryGetData<bool>(requiredFlag, out var ready) || !ready))
                return;

            contacts.Add(other, new Contact { Player = player, Count = 1, NextTick = Time.fixedTimeAsDouble + stayInterval });
            HasTriggered = true;
            onEnter.Invoke(player);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!isActiveAndEnabled) return;
            if (!contacts.TryGetValue(other, out var contact))
            {
                OnTriggerEnter(other);
                return;
            }
            if (!contact.Player || PlayerOf(other) != contact.Player)
            {
                Remove(other);
                return;
            }

            double now = Time.fixedTimeAsDouble;
            if (now < contact.NextTick) return;
            contact.NextTick = now + Mathf.Max(stayInterval, Time.fixedDeltaTime * 0.5f);
            onStay.Invoke(contact.Player);
        }

        private void OnTriggerExit(Collider other) => Remove(other);

        private void Remove(Collider other)
        {
            if (!contacts.TryGetValue(other, out var contact)) return;
            contacts.Remove(other);
            if (--contact.Count == 0 && contact.Player && contact.Player.CompareTag("Player"))
                onExit.Invoke(contact.Player);
        }

        private void FixedUpdate()
        {
            // Unity can omit exit callbacks when colliders are destroyed or disabled.
            if (contacts.Count == 0) return;
            stale.Clear();
            foreach (var pair in contacts)
            {
                var other = pair.Key;
                if (!volume || !volume.enabled || !volume.isTrigger || !other || !other.enabled ||
                    !other.gameObject.activeInHierarchy || PlayerOf(other) != pair.Value.Player)
                    stale.Add(other);
            }
            foreach (var other in stale) Remove(other);
        }

        private void OnDisable() => contacts.Clear();
        public void Rearm() => HasTriggered = false;

        // Bind these methods to On Enter with a static string in the Inspector.
        public void LoadScene(string sceneName) => SceneTransitionManager.LoadScene(sceneName);

        public void StartDialogue(string dialogueName)
        {
            var manager = Einferia.EinferiaManager.Instance;
            if (manager) manager.StartDialog(dialogueName);
            else Debug.LogWarning("TriggerZone: no EinferiaManager in scene.", this);
        }
    }
}
