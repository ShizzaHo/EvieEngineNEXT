`GameItemsRegistry` — runtime регистр предметов.

Позволяет получать предметы по:

- `id`
- `name`

Использует singleton:

```cs
GameItemsRegistry.Instance
```

---

# Свойства

## itemsLib

```cs
[SerializeField] private GameItemsLib itemsLib;
```

Ссылка на библиотеку предметов.

---

# Singleton

```cs
public static GameItemsRegistry Instance { get; private set; }
```

Создаётся в `Awake()`.

---

# Методы

## GetItemFromID

```cs
public GameItem GetItemFromID(string itemID)
```

Возвращает `GameItem` по уникальному ID.

Если предмет не найден — возвращает `null`.

---

## GetItemFromName

```cs
public GameItem GetItemFromName(string itemName)
```

Возвращает `GameItem` по имени.

Если предмет не найден — возвращает `null`.

---

# Пример использования

```cs
GameItem sword = GameItemsRegistry.Instance
                     .GetItemFromID("sword001");

GameItem potion = GameItemsRegistry.Instance
                     .GetItemFromName("Зелье лечения");
```

---

# Замечания

- `itemsLib` должен быть назначен в инспекторе.
- Если библиотека пустая или не назначена — методы вернут `null` и выдадут предупреждение.