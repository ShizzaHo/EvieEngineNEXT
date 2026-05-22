`GameItem` — ScriptableObject, представляющий игровой предмет.

Создаётся через:

```text
ПКМ → Create → Evie Engine NEXT → Игровые системы → Система предметов → Категории → Обычный
```

---

# Свойства

## itemTag

```cs
public string itemTag
```

Тег предмета для поиска или фильтрации.

Пример:

```text
weapon
potion
armor
```

---

## id

```cs
public string id
```

Уникальный идентификатор предмета.

---

## name

```cs
public string name
```

Название предмета.

---

## description

```cs
public string description
```

Описание предмета.

---

## rarity

```cs
public GameItemsRarity rarity
```

Редкость предмета:

- `common`
- `uncommon`
- `rare`
- `epic`
- `legendary`

---

## icon

```cs
public Sprite icon
```

Иконка предмета.

---

# Пример создания предмета

```cs
GameItem sword = ScriptableObject.CreateInstance<GameItem>();
sword.id = "sword001";
sword.name = "Длинный меч";
sword.description = "Обычный меч.";
sword.rarity = GameItemsRarity.common;
sword.icon = swordSprite;
```