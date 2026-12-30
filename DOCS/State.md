# Состояние игры и пауза

[Все разделы](README.md)

`StateManager.Game` хранит один основной режим и временные экраны поверх него. При первом обращении в Play Mode создаётся менеджер с режимом `Gameplay`. Чтобы выбрать другой старт, заранее поместите `StateManager` на отдельный корневой объект первой сцены.

| Что открыть | Как открыть |
|---|---|
| Boot, MainMenu, Loading, Gameplay, GameOver, Victory | `TrySet` заменяет режим и закрывает все временные экраны |
| Inventory, Dialogue, Cutscene | `TryPush` из Gameplay |
| Paused | `TryPause()` при основном режиме Gameplay |
| Settings | `TryPush` поверх MainMenu или Paused |

## Вернуться туда, где игрок поставил паузу

```csharp
using EvieEngineNEXT.Managers;

// Внутри метода, когда игра в Gameplay
var game = StateManager.Game;
game.TryPush(GameState.Dialogue);
game.TryPause();
game.TryResume();
Debug.Log(game.Current); // Dialogue
game.TryPop(GameState.Dialogue);
```

Методы `Try…` возвращают `false` при отказе. Например, если поверх паузы открыты настройки, сначала вызовите `TryPop(GameState.Settings)`. При включённом `Freeze On Pause` менеджер сохраняет и восстанавливает прежний масштаб времени.

## Отслеживание и запреты

`Current` показывает верхний экран, `BaseState` — основной режим, `Previous` — предыдущий верхний экран. `AllowsPlayerControl` истинно только в Gameplay. Для своего контроллера проверяйте это свойство перед чтением ввода.

`Changed` передаёт `From`, `To`, `Action` и `Reason`. Обработчик `Guard` может запретить переход, вернув `false`. Проверка `Can` тоже вызывает ограничения. Изнутри обработчика новый переход отклоняется.

**Проверка.** В Play Mode выберите менеджер и посмотрите стек в Inspector. Для проверки правил запустите **Tools → EENEXT → Check StateManager**.

## Исходный код

[GameStateFlow.cs](../EvieEngineNEXT/Managers/StateManager/GameStateFlow.cs) · [StateManager.cs](../EvieEngineNEXT/Managers/StateManager/StateManager.cs) · [StateFlowChecks.cs](../EvieEngineNEXT/Managers/StateManager/Editor/StateFlowChecks.cs) · [StateManagerEditor.cs](../EvieEngineNEXT/Managers/StateManager/Editor/StateManagerEditor.cs)

[К оглавлению](README.md) · Далее — [Данные игры и сохранения](Data.md)
