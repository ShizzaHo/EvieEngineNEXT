`GameItemsLib` — библиотека предметов.

Позволяет:

- хранить набор предметов;
- автоматически искать предметы по тегу в проекте.

---

# Свойства

## items

```cs
public GameItem[] items
```

Массив предметов.

---

## itemTagForSearch

```cs
public string itemTagForSearch
```

Тег для автоматического поиска предметов.

---

# Автоматический поиск

## AutomaticFinderItems()

```cs
public void AutomaticFinderItems()
```

Используется в Editor:

- ищет все `GameItem` в проекте;
- фильтрует по `itemTagForSearch`;
- обновляет массив `items`;
- сохраняет изменения ассета.

Пример:

```cs
GameItemsLib lib = ...;
lib.itemTagForSearch = "weapon";
lib.AutomaticFinderItems();
```

После выполнения в `items` будут все предметы с тегом `"weapon"`.

---

# Пример использования

```cs
foreach(GameItem item in lib.items)
{
    Debug.Log(item.name);
}
```