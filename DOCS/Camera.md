# Камера и эффекты движения

[Все разделы](README.md)

## Подключить обзор

1. Создайте объект камеры отдельно от капсулы игрока. Добавьте `FPCCamera`.
2. В `Player` укажите [контроллер](FPC.md), в `Anchor Position` — его дочернюю точку `Eye`, в `Output Camera` — камеру мира.
3. Включите `Pin To Anchor` для следования за глазами и `Lock Cursor` для захвата мыши. Настройте `Sensitivity`, `Smooth Speed` и границы наклона.
4. Для одиночного доступа через `FPCCamera.Instance` включите `Use Singleton`.

## Настроить эффекты

Компонент хранит список `FPCAnimation`. Ходьба, спринт, дыхание, прыжок, приземление и тряска регулируются отдельно. Сначала меняйте вес одного эффекта. Повторное добавление того же типа может усилить движение.

```csharp
// view — FPCCamera. Например, при взрыве рядом с игроком.
view.Shake(0.6f, 0.25f);
```

Чтобы показать объект во время разговора, вызовите `view.DisableLook()`, затем `view.LookAt(target)`. Для возврата управления вызовите `view.EnableLook()`. `SetRotation(yaw, pitch)` задаёт углы в градусах. `SetFOV(55)` меняет базовый угол обзора, `ResetFOV()` восстанавливает исходный.

**Проверка.** При приседании камера должна опускаться вместе с игроком. Если `Shake` не виден, проверьте, что эффект Shake есть в списке и включён. В шутере угол обзора при прицеливании задаёт [HandsView](Hands.md).

## Исходный код

[FPCCamera.cs](../EvieEngineNEXT/GameSystems/CharacterControllers/FPC/FPCCamera.cs) · [FPCAnimation.cs](../EvieEngineNEXT/GameSystems/CharacterControllers/FPC/CameraEffects/FPCAnimation.cs) · [FPCCameraEditor.cs](../EvieEngineNEXT/GameSystems/CharacterControllers/FPC/Editor/FPCCameraEditor.cs)

[К оглавлению](README.md) · Далее — [Библиотека предметов](Items.md)
