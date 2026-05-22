!!!

Зависимости от модулей EvieEngineNEXT: НЕТ

!!!

<hr>

`DataManager` — система хранения данных в памяти (Runtime Data Storage).

Позволяет:

- сохранять данные по ключу;
- получать данные;
- проверять существование данных;
- удалять данные;
- экспортировать всё в JSON;
- импортировать данные из JSON;
- автоматически восстанавливать типы.

Работает как Singleton через:

```cs
DataManager.Instance
```

Используется как центральное хранилище игровых данных.

Примеры данных:

```text
HP
Coins
PlayerPosition
CurrentLevel
Inventory
Settings
```

---

# Как работает

Система хранит данные в:

```cs
Dictionary<string, object>
```

Где:

- `string` — ключ;
- `object` — значение любого типа.

Пример:

```text
"Coins" -> 150
"PlayerName" -> "Alex"
"IsDead" -> false
```

---

# Singleton

Доступ к менеджеру:

```cs
DataManager.Instance
```

В `Awake()` создаётся одна глобальная копия.

```cs
private void Awake()
{
    if (Instance != null &&
        Instance != this)
    {
        Destroy(gameObject);
        return;
    }

    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```

Если объект уже существует — дубликат удаляется.

Объект не уничтожается между сценами.

---

# Работа с данными

## SetData()

```cs
SetData<T>(
    string key,
    T value
)
```

Добавляет или заменяет данные.

Если ключ уже существует — значение будет перезаписано.

### Параметры

```cs
string key
```

Ключ данных.

```cs
T value
```

Сохраняемое значение.

### Пример

Сохранение числа:

```cs
DataManager.Instance.SetData(
    "Coins",
    150
);
```

Сохранение строки:

```cs
DataManager.Instance.SetData(
    "PlayerName",
    "Alex"
);
```

Сохранение bool:

```cs
DataManager.Instance.SetData(
    "IsDead",
    false
);
```

Сохранение кастомного объекта:

```cs
DataManager.Instance.SetData(
    "PlayerData",
    playerData
);
```

---

## GetData()

```cs
GetData<T>(
    string key
)
```

Получает данные по ключу.

Возвращает:

```cs
T
```

Если ключ отсутствует:

```cs
default(T)
```

### Как работает

1. Проверяет наличие ключа;
2. Проверяет соответствие типа;
3. Возвращает значение.

Если тип не совпадает — выводится ошибка.

### Пример

Получение числа:

```cs
int coins =
    DataManager.Instance
        .GetData<int>(
            "Coins"
        );
```

Получение строки:

```cs
string playerName =
    DataManager.Instance
        .GetData<string>(
            "PlayerName"
        );
```

Получение объекта:

```cs
PlayerData player =
    DataManager.Instance
        .GetData<PlayerData>(
            "PlayerData"
        );
```

---

### Ошибка типа

Если тип не совпадает:

```cs
int hp =
    DataManager.Instance
        .GetData<int>(
            "PlayerName"
        );
```

будет ошибка:

```text
Type mismatch
Stored type: String
Requested type: Int32
```

---

## HasData()

```cs
HasData(string key)
```

Проверяет наличие данных.

Возвращает:

```cs
bool
```

### Пример

```cs
if (
    DataManager.Instance
        .HasData("Coins")
)
{
    Debug.Log("Данные существуют");
}
```

---

## RemoveData()

```cs
RemoveData(string key)
```

Удаляет данные.

Возвращает:

```cs
bool
```

- `true` — удалено;
- `false` — ключ не найден.

### Пример

```cs
DataManager.Instance.RemoveData(
    "Coins"
);
```

---

# JSON

`DataManager` умеет сохранять всё содержимое словаря в JSON.

Каждый элемент хранится как:

```text
ключ
тип
значение
```

Это позволяет системе автоматически восстанавливать тип данных после загрузки.

---

## ExportDataToJSON()

```cs
ExportDataToJSON()
```

Экспортирует все данные в JSON.

Возвращает:

```cs
string
```

### Как работает

1. Создаёт контейнер данных;
2. Проходит по всему словарю;
3. Сохраняет:

- ключ;
- тип;
- JSON значения;

4. Собирает итоговый JSON.

### Пример

```cs
string json =
    DataManager.Instance
        .ExportDataToJSON();
```

---

### Пример JSON

```json
{
  "items": [
    {
      "key": "Coins",
      "type": "System.Int32",
      "json": "{\"value\":\"150\"}"
    },
    {
      "key": "PlayerName",
      "type": "System.String",
      "json": "{\"value\":\"Alex\"}"
    }
  ]
}
```

---

## ImportDataFromJSON()

```cs
ImportDataFromJSON(
    string json
)
```

Импортирует данные из JSON.

Возвращает:

```cs
bool
```

### Как работает

1. Проверяет JSON;
2. Читает `SerializableData`;
3. Очищает текущее хранилище;
4. Восстанавливает тип каждого объекта;
5. Конвертирует значения;
6. Записывает обратно в словарь.

### Пример

```cs
bool success =
    DataManager.Instance
        .ImportDataFromJSON(
            json
        );
```

---

# Конвертация типов

## ConvertValue()

```cs
ConvertValue(
    string value,
    Type type
)
```

Внутренний метод восстановления типов.

Поддерживает:

```text
string
int
float
double
bool
long
short
enum
```

Для сложных объектов используется:

```cs
JsonUtility.FromJson()
```

---

## Enum

Поддерживается автоматическое восстановление enum.

Пример:

```cs
public enum WeaponType
{
    Pistol,
    Shotgun
}
```

Сохранение:

```cs
DataManager.Instance.SetData(
    "Weapon",
    WeaponType.Pistol
);
```

Загрузка:

```cs
WeaponType weapon =
    DataManager.Instance
        .GetData<WeaponType>(
            "Weapon"
        );
```

---

# Внутренние классы

## DataWrapper

```cs
DataWrapper
```

Временный контейнер для хранения значения.

```cs
public class DataWrapper
{
    public string value;
}
```

Используется для сериализации.

---

## SerializableData

```cs
SerializableData
```

Контейнер всех сохранённых данных.

Содержит:

```cs
List<DataItem>
```

---

## DataItem

```cs
DataItem
```

Одна запись данных.

Хранит:

```cs
key
type
json
```

---

## Wrapper

```cs
Wrapper
```

Вспомогательный класс-обёртка.

На данный момент системой не используется.

---

# Пример использования

## Сохранение данных

```cs
DataManager.Instance.SetData(
    "Coins",
    250
);

DataManager.Instance.SetData(
    "PlayerName",
    "Alex"
);

DataManager.Instance.SetData(
    "IsDead",
    false
);
```

---

## Получение данных

```cs
int coins =
    DataManager.Instance
        .GetData<int>(
            "Coins"
        );

string playerName =
    DataManager.Instance
        .GetData<string>(
            "PlayerName"
        );
```

---

## Проверка

```cs
if (
    DataManager.Instance
        .HasData("Coins")
)
{
    Debug.Log("Coins найден");
}
```

---

## Удаление

```cs
DataManager.Instance.RemoveData(
    "Coins"
);
```

---

## Экспорт в JSON

```cs
string json =
    DataManager.Instance
        .ExportDataToJSON();
```

---

## Импорт

```cs
DataManager.Instance
    .ImportDataFromJSON(
        json
    );
```

# Ограничения

Текущая реализация хранит значения через:

```cs
ToString()
```

Из-за этого сложные объекты могут сериализоваться некорректно без собственной JSON-логики.

Лучше всего работают:

- примитивы;
- строки;
- enum;
- простые serializable-классы.