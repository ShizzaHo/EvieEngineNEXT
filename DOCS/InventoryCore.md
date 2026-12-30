# Базовый инвентарь

[Все разделы](README.md)

Используйте `InventoryCore` для простого учёта предметов по ID. Для двух экземпляров одного оружия с разными магазинами откройте [Loadout](Loadout.md).

## Выдать и забрать предмет

1. Добавьте `InventoryCore` на объект игрока.
2. Задайте размер `Slots`, например 12. Пустая позиция может быть `null` или слотом без ID с нулевым количеством. Массив не расширяется автоматически.
3. Передайте компонент в поле `bag` своего скрипта. Если включили `Use Singleton`, он доступен через `InventoryCore.instance` с маленькой буквы.

```csharp
// bag — EvieEngineNEXT.GameSystems.InventoryCore.InventoryCore
var slot = bag.AddItemFromID("medkit", 2);
if (slot != null && bag.HasItemFromID("medkit", 2))
    bag.RemoveItemFromID("medkit", 1);
```

Останется одна аптечка. Добавление сначала увеличивает существующий стек, затем ищет свободное место. При отказе вернётся `null`. Удаление возвращает `false`, если предметов мало. Сам инвентарь не сверяет ID с [библиотекой](Items.md).

## Сохранить и восстановить

```csharp
string snapshot = bag.ExportToBase64();
bag.ImportFromBase64(snapshot);
```

Для читаемого JSON используйте `ExportToJson(false)` и `ImportFromJson(json)`. Для Base64 по умолчанию включён GZip. Если отключаете сжатие, передайте `false` и при импорте. Строку нужно хранить отдельно, например в [DataManager](Data.md).

**Проверка.** Удалите последний предмет и добавьте его заново. При ошибке импорта проверьте Console. Встроенный импорт разрешает `InventorySlot` и `InventorySlotTest`, а повторяющиеся ID отвергает.

## Исходный код

[InventoryCore.cs](../EvieEngineNEXT/GameSystems/InventoryCore/InventoryCore.cs) · [InventorySlot.cs](../EvieEngineNEXT/GameSystems/InventoryCore/InventorySlot.cs)

[К оглавлению](README.md) · Далее — [Триггеры и зоны урона](Triggers.md)
