# Плавная смена сцен

[Все разделы](README.md)

## Перейти на другой уровень

1. Добавьте целевую сцену в список сцен активного профиля сборки Unity.
2. Передайте её имя без расширения. В примере `Level02` нужно заменить на имя вашего уровня.
3. Запустите переход из кнопки через собственный метод или из [TriggerZone](Triggers.md) через `LoadScene(string)`.

```csharp
public void NextLevel()
{
    if (!SceneTransitionManager.IsTransitioning)
        SceneTransitionManager.LoadScene("Level02");
}
```

Для ожидания из асинхронного метода используйте `await SceneTransitionManager.LoadSceneAsync("Level02")`. Повторный запуск во время активного перехода игнорируется. Проверяйте Console при ошибке, метод не возвращает признак успеха.

## Изменить внешний вид

Префаб `Managers/SceneTransition/Resources/EENEXT/LoadingCanvas.prefab` создаётся автоматически. `Fade Duration` задаёт время каждого затемнения и проявления. `LoadingRadial` управляет двумя изображениями. Анимация работает и при нулевом масштабе времени.

После затемнения предусмотрена случайная задержка 1–3 секунды. Затем сцена загружается в режиме Single. Старые объекты сцены выгружаются. [StateManager](State.md) не переключается автоматически.

**Проверка.** Если переход не начался, проверьте имя и включение сцены в сборку. Демо шутера можно открывать вручную в редакторе без добавления в сборку.

## Исходный код

[LoadingRadial.cs](../EvieEngineNEXT/Managers/SceneTransition/LoadingRadial.cs) · [SceneTransitionCanvas.cs](../EvieEngineNEXT/Managers/SceneTransition/SceneTransitionCanvas.cs) · [SceneTransitionManager.cs](../EvieEngineNEXT/Managers/SceneTransition/SceneTransitionManager.cs)

[К оглавлению](README.md) · Далее — [Звук и настройки громкости](Audio.md)
