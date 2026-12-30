# Данные игры и сохранения

[Все разделы](README.md)

`DataManager` хранит значения по строковым ключам и переживает смену сцены. Добавьте компонент на отдельный корневой объект первой сцены. Обращайтесь к нему после `Awake`, например из `Start`.

## Разрешить вход в зону

```csharp
using EvieEngineNEXT.Managers;

// Когда игрок забрал ключ
var data = DataManager.Instance;
data.SetData("gate.hasKey", true);
if (data.TryGetData<bool>("gate.hasKey", out var unlocked) && unlocked)
    Debug.Log("Вход открыт");
```

В [TriggerZone](Triggers.md) впишите `gate.hasKey` в `Required Flag`. Значение должно иметь тип `bool`. Строка `"true"` не подходит.

## Сохранить между запусками

```csharp
var data = DataManager.Instance;
string json = data.ExportDataToJSON();
if (json != null)
{
    PlayerPrefs.SetString("demo.progress", json);
    PlayerPrefs.Save();
}
```

При следующем запуске передайте `PlayerPrefs.GetString("demo.progress")` в `data.ImportDataFromJSON(...)`. Метод возвращает `bool` и при успехе **заменяет весь набор** значений. Для пользовательских классов зарегистрируйте тип через `RegisterType<T>()` до импорта. Формат текущей версии — JSON версии 2.

`HasData` проверяет ключ, `RemoveData` удаляет один ключ, `Clear` очищает всё в памяти. Сам по себе экспорт не записывает файл.

**Проверка.** Перезапустите Play Mode, загрузите строку и повторите `TryGetData<bool>`. Если ключ не найден, проверьте результат импорта и тип значения.

## Исходный код

[DataManager.cs](../EvieEngineNEXT/Managers/DataManager/DataManager.cs)

[К оглавлению](README.md) · Далее — [События между компонентами](Messages.md)
