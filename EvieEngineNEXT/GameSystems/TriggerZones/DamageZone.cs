using UnityEngine;
using UnityEngine.Events;

namespace EvieEngineNEXT.GameSystems.TriggerZones
{
    public interface IZoneDamageReceiver
    {
        void TakeDamage(float damage);
    }

    [RequireComponent(typeof(TriggerZone)), DisallowMultipleComponent]
    [AddComponentMenu("Evie Engine NEXT/Damage Zone")]
    public sealed class DamageZone : MonoBehaviour
    {
        [SerializeField, Min(0)] private float damage = 25f;
        [Tooltip("Optional alternative for a health component without IZoneDamageReceiver.")]
        public UnityEvent<float> onDamage = new();

        private TriggerZone zone;

        private void OnEnable()
        {
            zone = GetComponent<TriggerZone>();
            zone.onStay.AddListener(Apply);
        }

        private void OnDisable()
        {
            if (zone) zone.onStay.RemoveListener(Apply);
        }

        private void Apply(GameObject player)
        {
            if (!player || !player.CompareTag("Player")) return;
            if (player.TryGetComponent<IZoneDamageReceiver>(out var receiver))
                receiver.TakeDamage(damage);
            else
                onDamage.Invoke(damage);
        }
    }
}
