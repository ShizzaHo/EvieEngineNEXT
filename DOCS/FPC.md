# Персонаж от первого лица

[Все разделы](README.md)

## Собрать игрока

1. Создайте объект `Player` с тегом `Player`. Добавьте `Rigidbody` и вертикальный `CapsuleCollider`. Для начала подойдут высота 2, радиус 0,36 и центр в начале координат объекта.
2. Выберите **один** контроллер. `FPCController` отвечает за ходьбу, бег и прыжки. `DynamicFPCController` добавляет приседание, скольжение, ступени и движущиеся платформы. Для шутера используйте [ShooterRig](ShooterRig.md).
3. В `Ground Layer` включите слой пола. Для капсулы из примера задайте `Probe Radius = 0.36` и `Ground Distance = 1.03`. Оставьте `Ground Check` пустым, если тело расположено по центру капсулы.
4. Создайте дочерний `Eye` на высоте глаз. Настройте [FPCCamera](Camera.md) и укажите её Transform в `Camera Transform`.
5. Если нужен `FPCController.Instance`, включите `Use Singleton` на выбранном игроке.

## Управлять из кода

В примере `player` — ссылка на `FPCController`. Выполняйте строки по месту, например при начале и завершении кат-сцены.

```csharp
player.DisableMovement();
player.Teleport(new Vector3(0, 1, 5));
player.EnableMovement();
```

`Jump()` запрашивает прыжок с учётом контакта с землёй. `Jumped` сообщает о прыжке, `Landed` передаёт скорость приземления. У динамического контроллера есть `SetCrouch(bool)` и `RequestSlide()`.

**Проверка.** Пройдите по полу, прыгните, затем разбегитесь с Shift и нажмите левый Ctrl. Если игрок стоит на месте, проверьте фокус Game, `MovementEnabled`, `Time.timeScale` и оси `Horizontal`, `Vertical`. Контроллер читает старый Unity Input, в этом проекте включены обе системы ввода.

## Исходный код

[DynamicFPCController.cs](../EvieEngineNEXT/GameSystems/CharacterControllers/FPC/DynamicFPCController.cs) · [FPCController.cs](../EvieEngineNEXT/GameSystems/CharacterControllers/FPC/FPCController.cs)

[К оглавлению](README.md) · Далее — [Камера и эффекты движения](Camera.md)
