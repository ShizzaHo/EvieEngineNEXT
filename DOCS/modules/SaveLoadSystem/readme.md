!!!

Зависимости от модулей EvieEngineNEXT: `DataManager`

!!!

<hr>

`SaveLoadSystem` — система сохранения и загрузки данных игры в файл.

Позволяет:

- сохранять данные;
- загружать сохранения;
- удалять сохранения;
- проверять наличие файла сохранения;
- использовать разные системные директории;
- шифровать сохранения через AES.

Работает как Singleton через:

```cs
SaveLoadSystem.Instance
```

---

# SaveLoadSettings

`SaveLoadSettings` — ScriptableObject с настройками файловой системы и шифрования.

Создаётся через:

```text
Evie Engine NEXT/
Managers/
SaveLoad/
Создать настройки
```

## Настройки

### savesPath

```cs
public string savesPath;
```

Дополнительный путь для сохранений.

Пример:

```text
Saves/
Profiles/
```

---

### defaultSaveName

```cs
public string defaultSaveName
```

Имя сохранения по умолчанию.

Используется если в `Save()` или `Load()` имя не указано.

Пример:

```cs
"defaultSave"
```

---

### saveFileExtension

```cs
public string saveFileExtension
```

Расширение файла сохранения.

Пример:

```cs
".EENEXTSAVE"
```

---

### useSystemDir

```cs
public SystemDirs useSystemDir;
```

Системная директория, относительно которой строится путь.

---

### needEncryption

```cs
public bool needEncryption;
```

Включает AES-шифрование.

Если `true` — данные будут зашифрованы перед записью.

---

### encryptionKey

```cs
public string encryptionKey;
```

Ключ шифрования.

Используется для:

- шифрования;
- расшифровки.

Если ключ отличается — загрузка не сможет прочитать файл.

---

## SystemDirs

```cs
public enum SystemDirs
```

Список поддерживаемых директорий.

### absolute

Использует абсолютный путь:

```cs
settings.savesPath
```

Без модификаций.

---

### dataPath

```cs
Application.dataPath
```

Папка `Assets`.

---

### directoryPath

```cs
Directory.GetCurrentDirectory()
```

Текущая папка запуска приложения.

---

### persistentDataPath

```cs
Application.persistentDataPath
```

Рекомендуемый путь для сохранений.

Unity автоматически создаёт безопасную папку для приложения.

---

### temporaryCachePath

```cs
Application.temporaryCachePath
```

Временные файлы.

Могут удаляться системой.

---

### streamingAssetsPath

```cs
Application.streamingAssetsPath
```

Папка `StreamingAssets`.

---

### documents

Папка:

```text
Документы
```

---

### desktop

Папка:

```text
Рабочий стол
```

---

### downloads

Папка:

```text
Downloads
```

---

### userProfile

Домашняя папка пользователя.

---

### appDataRoaming

```text
AppData/Roaming
```

---

### AppDataLocal

```text
AppData/Local
```

---

# Singleton

Доступ к системе:

```cs
SaveLoadSystem.Instance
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

# Сохранение

## Save()

```cs
Save(string saveName = "")
```

Сохраняет данные в файл.

Возвращает:

```cs
bool
```

- `true` — сохранение успешно;
- `false` — ошибка.

### Как работает

1. Получает путь файла;
2. Создаёт директорию если её нет;
3. Получает JSON из `DataManager`;
4. При необходимости шифрует;
5. Записывает файл.

### Пример

Сохранение с именем:

```cs
SaveLoadSystem.Instance.Save(
    "PlayerSave"
);
```

Сохранение по умолчанию:

```cs
SaveLoadSystem.Instance.Save();
```

Используется:

```cs
settings.defaultSaveName
```

---

# Загрузка

## Load()

```cs
Load(string saveName = "")
```

Загружает сохранение.

Возвращает:

```cs
bool
```

- `true` — загрузка успешна;
- `false` — ошибка.

### Как работает

1. Проверяет наличие файла;
2. Читает содержимое;
3. Расшифровывает (если включено);
4. Передаёт JSON в:

```cs
DataManager.Instance.ImportDataFromJSON()
```

### Пример

```cs
SaveLoadSystem.Instance.Load(
    "PlayerSave"
);
```

Загрузка сохранения по умолчанию:

```cs
SaveLoadSystem.Instance.Load();
```

---

# Удаление сохранения

## DeleteSave()

```cs
DeleteSave(string saveName = "")
```

Удаляет файл сохранения.

Возвращает:

```cs
bool
```

### Пример

```cs
SaveLoadSystem.Instance.DeleteSave(
    "PlayerSave"
);
```

---

# Проверка существования сохранения

## SaveExists()

```cs
SaveExists(string saveName = "")
```

Проверяет существование файла.

Возвращает:

```cs
bool
```

### Пример

```cs
if (
    SaveLoadSystem.Instance
        .SaveExists("PlayerSave")
)
{
    Debug.Log("Сохранение найдено");
}
```

---

# Шифрование

Система использует:

```text
AES
```

С ключом, созданным через:

```text
Rfc2898DeriveBytes
```

Параметры:

- `SHA256`;
- `10000` итераций;
- salt:

```text
EvieEngineNEXT_Salt
```

---

## Encrypt()

```cs
Encrypt(
    string text,
    string password
)
```

Шифрует строку.

Возвращает:

```cs
string
```

в формате:

```text
Base64
```

Используется внутри системы.

---

## Decrypt()

```cs
Decrypt(
    string encryptedText,
    string password
)
```

Расшифровывает данные.

Используется только системой.

---

# Работа с путями

## GetSavePath()

```cs
GetSavePath(
    string saveName = ""
)
```

Формирует полный путь к сохранению.

### Как строится путь

1. Берётся имя сохранения;
2. Если имя пустое:

```cs
defaultSaveName
```

3. Добавляется расширение:

```cs
saveFileExtension
```

4. Комбинируется с базовой директорией.

Пример результата:

```text
C:/Users/User/AppData/
LocalLow/Game/Saves/
save1.EENEXTSAVE
```

---

## GetBasePath()

```cs
GetBasePath()
```

Возвращает базовую директорию.

Использует:

```cs
settings.useSystemDir
```

Если выбран:

```cs
SystemDirs.absolute
```

используется:

```cs
settings.savesPath
```

иначе строится путь через системную директорию Unity/Windows.

---

# Пример настройки

## SaveLoadSettings

```text
savesPath:
Saves/

defaultSaveName:
player

saveFileExtension:
.EENEXTSAVE

useSystemDir:
persistentDataPath

needEncryption:
true

encryptionKey:
MySecretPassword123
```

Финальный путь:

```text
persistentDataPath/Saves/
player.EENEXTSAVE
```

---

# Пример использования

## Сохранение

```cs
SaveLoadSystem.Instance.Save(
    "slot1"
);
```

---

## Загрузка

```cs
SaveLoadSystem.Instance.Load(
    "slot1"
);
```

---

## Проверка существования

```cs
bool exists =
    SaveLoadSystem.Instance
        .SaveExists("slot1");
```

---

## Удаление

```cs
SaveLoadSystem.Instance.DeleteSave(
    "slot1"
);
```