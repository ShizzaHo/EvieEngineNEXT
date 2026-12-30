using System;
using Newtonsoft.Json;

namespace EvieShooterCore.Inventory
{
    // All owners must use the same definitions. Prices are integral DC units.
    public sealed class InventorySession
    {
        public Loadout Player { get; }
        public Loadout Storage { get; }
        public Loadout Merchant { get; }
        public int Money { get; private set; }
        public int MerchantMoney { get; private set; }

        public InventorySession(Loadout player, int money, int merchantMoney)
        {
            Player = player;
            Storage = player.EmptyCopy();
            Merchant = player.EmptyCopy();
            Money = Math.Max(0,money);
            MerchantMoney = Math.Max(0,merchantMoney);
        }

        public bool Trade(StackEntry item, int count, bool buy)
        {
            if (item == null || !item.Item.allowSell || count < 1 || item.Item.price < 0) return false;
            long price = (long)item.Item.price * count;
            int debit = buy ? Money : MerchantMoney, credit = buy ? MerchantMoney : Money;
            if (price > debit || price > int.MaxValue - credit) return false;
            if (!(buy ? Merchant : Player).Transfer(item,count,buy ? Player : Merchant)) return false;
            Money += buy ? -(int)price : (int)price;
            MerchantMoney += buy ? (int)price : -(int)price;
            return true;
        }

        private sealed class Save
        {
            public string player, storage, merchant;
            public int money, merchantMoney;
        }

        public string Export() => JsonConvert.SerializeObject(new Save
        {
            player = Player.Export(), storage = Storage.Export(), merchant = Merchant.Export(),
            money = Money, merchantMoney = MerchantMoney
        });

        public bool Restore(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return false;
            Save data;
            try { data = JsonConvert.DeserializeObject<Save>(json); }
            catch (JsonException) { return false; }
            if (data == null || data.money < 0 || data.merchantMoney < 0 ||
                !Player.EmptyCopy(Player.Capacity).Restore(data.player) ||
                !Storage.EmptyCopy(Storage.Capacity).Restore(data.storage) ||
                !Merchant.EmptyCopy(Merchant.Capacity).Restore(data.merchant)) return false;
            Money = data.money;
            MerchantMoney = data.merchantMoney;
            Storage.Restore(data.storage);
            Merchant.Restore(data.merchant);
            return Player.Restore(data.player);
        }
    }
}
