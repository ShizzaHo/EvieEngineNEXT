using UnityEngine;

namespace EvieShooterCore
{
    public sealed class ShooterPickup : MonoBehaviour
    {
        public ShooterItem item;
        public Loadout Contents { get; set; }
        [Min(1)] public int amount = 1;
        public bool Take(Loadout bag)
        {
            if (!isActiveAndEnabled || !item) return false;
            if (Contents != null)
            {
                if (Contents.Items.Count != 1 || !Contents.Transfer(Contents.Items[0], amount, bag)) return false;
            }
            else if (!bag.Add(item.id, amount)) return false;
            gameObject.SetActive(false);
            return true;
        }
    }
}
