# Игрок шутера на своей сцене

[Все разделы](README.md)

## Собрать игрока без демо

1. Создайте новый корневой объект `Player` с одноимённым тегом. Добавьте `Rigidbody`, вертикальный `CapsuleCollider` и `ShooterRig`. Проверьте наличие `ShooterMotor`, `ShooterStats` и `WeaponSystem`. Мотор уже наследует DynamicFPCController. Не добавляйте второй контроллер.
2. Установите игроку слой Ignore Raycast либо исключите его слой из `WeaponSystem → Hit Mask`. Проверьте, что слой пола входит в `Ground Layer`.
3. Создайте точку глаз и [камеру](Camera.md). Укажите на `ShooterRig` поля `Look` для FPCCamera и `Sight` для камеры мира. В `View Root` можно указать отдельный корень [рук](Hands.md).
4. Добавьте определения `ShooterItem` в `Additional Items` или передайте `GameItemsLib` через `Library`. Для примера нужны `vector` и `round` из `EvieShooterCore/Demo/Items`. Не повторяйте ID в двух списках.
5. Для начальных предметов можно назначить `Initial Inventory`. При запуске копируются количества с подходящими ID. Изменения в игровой сумке не записываются обратно в InventoryCore.

## Выдать оружие при старте

Добавьте этот скрипт на объект с ShooterRig. Он рассчитан на пустой рюкзак и два определения из шага 4.

```csharp
using UnityEngine;
using EvieShooterCore;
using System.Linq;

public class StarterKit : MonoBehaviour
{
    private void Start()
    {
        var bag = GetComponent<ShooterRig>().Bag;
        if (!bag.Add("vector") || !bag.Add("round", 90)) return;
        var gun = bag.Items.First(e => e.Item.id == "vector");
        if (bag.Equip(gun, "primary")) bag.Reload(gun);
    }
}
```

**Проверка.** В магазине будет 30 патронов, в резерве 60. На своей сцене назначьте `View Prefab` и `Shot Sound` для оружия. Процедурные модели, звуки, HUD и горячие клавиши сохранения создаются только в демо.

`Bind Desktop Controls` включает ShooterInput. При своём вводе отключите его и вызывайте [команды оружия](Weapons.md) самостоятельно. Движение и обзор по-прежнему используют ввод FPC. Для собственного меню отключите `ShooterInput.menus`.

## Исходный код

[ShooterInput.cs](../EvieEngineNEXT/EvieShooterCore/Gameplay/ShooterInput.cs) · [ShooterMotor.cs](../EvieEngineNEXT/EvieShooterCore/Gameplay/ShooterMotor.cs) · [ShooterRig.cs](../EvieEngineNEXT/EvieShooterCore/Gameplay/ShooterRig.cs)

[К оглавлению](README.md) · Далее — [Предметы и новые свойства](ShooterItems.md)
