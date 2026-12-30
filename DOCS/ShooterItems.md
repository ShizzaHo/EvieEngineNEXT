# Предметы и новые свойства

[Все разделы](README.md)

## Создать оружие

1. В Project выберите **Create → Evie Shooter → Item**. Сначала создайте патроны с `id = light_ammo`, тегом `ammo`, `Stack Limit = 120` и `Rounds Per Unit = 1`.
2. Создайте второй предмет с `id = carbine` и тегом `weapon`. Нажмите **Add feature → Weapon Spec**.
3. Задайте `Ammo Id = light_ammo`, `Magazine = 30`, `Interval = 0.1`, `Pellets = 1`. Включите `Automatic` для стрельбы при удержании. Укажите модель и звук.
4. Добавьте оба определения в каталог [ShooterRig](ShooterRig.md). ID должен совпадать посимвольно.

| Свойство | Когда добавлять |
|---|---|
| WeaponSpec | Оружие. Для ближнего боя включите `Melee` |
| Equipment | Экипировка с ключом слота и бонусами |
| Consumable | Восстановление HP, выносливости и временные эффекты |

`Price` задаёт цену единицы, `Allow Sell` разрешает торговлю, `Allow Drop` разрешает выброс. Оружие и экипировка занимают по одной позиции на экземпляр. Для остальных предметов действует `Stack Limit`.

## Добавить собственное свойство

Создайте C#-файл с классом ниже. После компиляции свойство появится в списке **Add feature**.

```csharp
[System.Serializable]
public sealed class Durability : EvieShooterCore.ItemFeature
{
    public int maximum = 100;
}
```

В игровом коде прочитайте `entry.Item.Get<Durability>()`. Определение общее для всех копий предмета. Текущее значение конкретного экземпляра храните в `entry.Data["wear"]` как строку. У пачки один набор данных. Если у каждого предмета должен быть свой износ, задайте `Stack Limit = 1`.

`Get<T>()` возвращает первое подходящее свойство. Для своего способа стрельбы реализуйте `IShotPattern`, для действия использования — `IUseAction`. Само добавление Durability не уменьшает прочность, этот шаг выполняет игровая логика.

## Исходный код

[ShooterItem.cs](../EvieEngineNEXT/EvieShooterCore/Items/ShooterItem.cs)

[К оглавлению](README.md) · Далее — [Рюкзак, слоты и сохранения](Loadout.md)
