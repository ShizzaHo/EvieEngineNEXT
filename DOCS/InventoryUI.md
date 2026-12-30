# Инвентарь TheLastHope, ящик и торговля

[Все разделы](README.md)

## Открыть и проверить

Запустите [InventoryDemo](Demo.md). Рюкзак открывается сразу. В другой демосцене используйте **Tab** или **I**.

1. Введите часть названия, описания или ID. Выберите одну или несколько категорий. Чтобы увидеть все предметы, очистите поиск и снимите фильтры.
2. Раскройте карточку. **Подробнее** показывает характеристики. Если кнопки не помещаются, прокрутите ряд действий горизонтально.
3. Перетащите оружие в слот I или II. Артефакты можно разместить в четырёх ячейках усилений. Щёлкните по занятому слоту или перетащите предмет в список, чтобы снять его.
4. Для выброса или передачи пачки выберите количество ползунком и подтвердите. Для подбора выброшенной вещи закройте меню, наведите прицел и нажмите **E**.

## Ящик и торговля

В демо вкладки **Рюкзак**, **Ящик** и **Магазин** доступны над списком. В карточке рюкзака выберите **В ящик** или **Продать**. В соответствующей вкладке появится обратное действие. Цена задана за единицу в DC. Сделка не пройдёт, если покупателю не хватает денег или места.

При создании своей сцены добавьте `InventoryHost` на объект [ShooterRig](ShooterRig.md) заранее, если нужно настроить `Enable Exchange`, `Starting Money`, `Merchant Budget` или `Pickup Prefab`. Без своего префаба выброшенный предмет выглядит как куб. Для заполнения магазина вызовите `host.Session.Merchant.Add("round", 30)` после привязки.

## Изменить внешний вид

Откройте `EvieShooterCore/Inventory/Resources/EvieShooterCore/InventoryCanvas.prefab` внутри папки EENEXT. В `Inventory/Prefabs` находятся карточки и кнопки. Сохраните имена `ItemList`, `ItemListOpenned` и путь `Scroll View/Viewport/Content`. Они используются в коде.

**Если мышь не работает**, проверьте EventSystem, модуль ввода и `GraphicRaycaster`. Если предмет не надевается, проверьте тип свойства и ключ слота. В ShooterRange для двух усилений используются `charm` и `vest`. [Как сохранить рюкзак и деньги](Loadout.md).

## Исходный код

[InventoryDrag.cs](../EvieEngineNEXT/EvieShooterCore/Inventory/Runtime/InventoryDrag.cs) · [InventoryHost.cs](../EvieEngineNEXT/EvieShooterCore/Inventory/Runtime/InventoryHost.cs) · [InventoryPanel.cs](../EvieEngineNEXT/EvieShooterCore/Inventory/Runtime/InventoryPanel.cs) · [InventorySlotView.cs](../EvieEngineNEXT/EvieShooterCore/Inventory/Runtime/InventorySlotView.cs) · [ItemQuantityWindow.cs](../EvieEngineNEXT/EvieShooterCore/Inventory/Runtime/ItemQuantityWindow.cs) · [ToggleVisual.cs](../EvieEngineNEXT/EvieShooterCore/Inventory/Runtime/ToggleVisual.cs)

[К оглавлению](README.md)
