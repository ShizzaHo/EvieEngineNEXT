# Библиотека предметов

[Все разделы](README.md)

## Добавить аптечку

1. В Project откройте **Create → Evie Engine NEXT → Игровые системы → Система предметов → Категории → Обычный**.
2. Задайте `id = medkit`, `itemTag = supply`, название, описание и иконку. ID должен быть уникальным и постоянным. Именно его хранит инвентарь.
3. В меню **Система предметов** выберите **Создать библиотеку предметов**. В `GameItemsLib` заполните `Items` вручную или задайте `Item Tag For Search = supply` и запустите поиск по тегу. Поиск заменяет текущий список совпадениями.
4. Добавьте на сцену `GameItemsRegistry` и назначьте библиотеку в `Items Lib`.

```csharp
using EvieEngineNEXT.GameSystems.ItemsCore;

// Внутри Start после создания реестра
var item = GameItemsRegistry.Instance.GetItemFromID("medkit");
if (item != null) Debug.Log(item.description);
```

`GetItemFromName` ищет по полю названия. При повторяющихся именах вернётся первое совпадение. Для игровой логики используйте ID.

**Как выбрать тип.** `GameItem` хранит описание предмета. У `GameItemWeapon` есть минимальный и максимальный урон. Для магазина патронов, стрельбы и модификаторов нужен [ShooterItem](ShooterItems.md). Количество в обычной игре хранит [InventoryCore](InventoryCore.md).

**Проверка.** Если поиск возвращает `null`, сверьте регистр ID, список `Items` и ссылку на библиотеку в сцене.

## Исходный код

[GameItem.cs](../EvieEngineNEXT/GameSystems/GameItemsLibrary/GameItem.cs) · [GameItemsLib.cs](../EvieEngineNEXT/GameSystems/GameItemsLibrary/GameItemsLib.cs) · [GameItemsRegistry.cs](../EvieEngineNEXT/GameSystems/GameItemsLibrary/GameItemsRegistry.cs) · [GameItemWeapon.cs](../EvieEngineNEXT/GameSystems/GameItemsLibrary/ItemsCategory/GameItemWeapon.cs)

[К оглавлению](README.md) · Далее — [Базовый инвентарь](InventoryCore.md)
