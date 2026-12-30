# Оружие, попадания и подбор

[Все разделы](README.md)

## Стрелять через API

`WeaponSystem` получает сумку через `Bind(stats, camera)`. В [ShooterRig](ShooterRig.md) это происходит автоматически. Для ручного управления отключите штатную привязку ввода. Пример для метода `Update`, где `guns` — ваш WeaponSystem.

```csharp
if (Input.GetKeyDown(KeyCode.Alpha1)) guns.Select(false);
if (Input.GetKeyDown(KeyCode.Alpha2)) guns.Select(true);
guns.Aim(Input.GetMouseButton(1));
if (Input.GetKeyDown(KeyCode.R)) guns.Reload();
if (Input.GetMouseButton(0)) guns.Fire(Input.GetMouseButtonDown(0));
```

`Fire(true)` означает новое нажатие, `Fire(false)` — удержание. Автоматический огонь учитывает `Interval` в секундах. Перезарядка списывает боезапас только после завершения. Смена слота прерывает её. `ReloadProgress` и `DrawProgress` подходят для индикаторов от 0 до 1.

## Сделать мишень

Добавьте коллайдер и скрипт на тот же объект или его родителя. Слой мишени должен входить в `Hit Mask`. Обычная стрельба игнорирует триггеры.

```csharp
using UnityEngine;
using EvieShooterCore;

public class PracticeTarget : MonoBehaviour, IDamageable
{
    public float hp = 60;
    public void TakeDamage(float amount)
    {
        hp -= amount;
        if (hp <= 0) gameObject.SetActive(false);
    }
}
```

`Fired` сообщает о выстреле, `Impact` передаёт точку попадания и наличие получателя урона. Для дробовика каждое попадание рассчитывается отдельно. При замене лучей через `IShotPattern` не списывайте второй патрон.

## Положить патроны на уровень

На объект с обычным коллайдером добавьте `ShooterPickup`. Назначьте определение из каталога и `Amount`. Наведите прицел, подойдите ближе 3,5 м и нажмите E. Если места нет или ID неизвестен, предмет останется на уровне.

## Исходный код

[ShooterPickup.cs](../EvieEngineNEXT/EvieShooterCore/Gameplay/ShooterPickup.cs) · [WeaponSystem.cs](../EvieEngineNEXT/EvieShooterCore/Gameplay/WeaponSystem.cs)

[К оглавлению](README.md) · Далее — [Руки, модель оружия и прицел](Hands.md)
