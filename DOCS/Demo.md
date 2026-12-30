# Запуск демо и управление

[Все разделы](README.md)

## Выберите сцену

| Хочу проверить | Что открыть |
|---|---|
| Стрельбу и движение | `Assets/EvieEngineNEXT/EvieShooterCore/Demo/ShooterRange.unity` в Project |
| Инвентарь TheLastHope | **Evie Engine NEXT → Shooter Core → Open TheLastHope Inventory** или `InventoryDemo.unity` в той же папке |

Нажмите **Play** и щёлкните в окне Game. Полигон, мишени и руки создаются при запуске. В сцене инвентаря сам Canvas также доступен для редактирования до запуска.

## Первый выстрел

На полигоне прицельтесь в круглую мишень и нажмите ЛКМ. После уничтожения мишени счётчик увеличится. В `InventoryDemo` оружие сначала снято. Откройте карточку «Охоты», назначьте слот I, закройте рюкзак, нажмите **1**, затем **R**. Одна упаковка заряжает 12 патронов.

| Клавиши | Действие |
|---|---|
| WASD, Shift, Space | Движение, бег, прыжок |
| Левый Ctrl | Присесть или начать подкат на скорости |
| ЛКМ, ПКМ, R | Выстрел, прицеливание, перезарядка |
| 1, 2 или колесо | Выбрать оружие |
| E | Подобрать предмет под прицелом с расстояния до 3,5 м |
| Tab или I | Открыть или закрыть рюкзак |
| H | Получить тестовый урон, чтобы проверить аптечку |
| F5, F9 | Сохранить или восстановить комплект текущей демосцены |
| P или Esc | Пауза. В рюкзаке Esc сначала закрывает активное окно |

**Диагностика.** В меню **Evie Engine NEXT → Shooter Core** есть **Validate demo** и **Validate inventory**. Результат выводится в Console. Если оружие не стреляет, проверьте выбранный слот, патроны, выносливость и захват мыши. [Как устроен инвентарь](InventoryUI.md).

## Исходный код

[RangeArm.cs](../EvieEngineNEXT/EvieShooterCore/Demo/RangeArm.cs) · [RangeArt.cs](../EvieEngineNEXT/EvieShooterCore/Demo/RangeArt.cs) · [RangeHud.cs](../EvieEngineNEXT/EvieShooterCore/Demo/RangeHud.cs) · [RangeTarget.cs](../EvieEngineNEXT/EvieShooterCore/Demo/RangeTarget.cs) · [ShooterRange.cs](../EvieEngineNEXT/EvieShooterCore/Demo/ShooterRange.cs) · [ShooterTools.cs](../EvieEngineNEXT/EvieShooterCore/Editor/ShooterTools.cs)

[К оглавлению](README.md) · Далее — [Игрок шутера на своей сцене](ShooterRig.md)
