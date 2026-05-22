`InventoryCore` — основной компонент системы инвентаря.

Позволяет:

- получать предмет по ID;
- добавлять предметы;
- проверять наличие предметов;
- удалять предметы;
- использовать singleton.

---

# Singleton

```cs
public static InventoryCore instance;
```

Опциональный singleton через `useSingleton`.

---

# Свойства

## useSingleton

```cs
public bool useSingleton;
```

Включает singleton-режим.

---

## slots

```cs
[SerializeReference] public InventorySlot[] slots;
```

Массив слотов инвентаря.

---

# Методы получения предмета

## GetItemFromID

```cs
public InventorySlot GetItemFromID(string id)
```

Возвращает слот по ID предмета.

---

# Методы добавления предмета

## AddItemFromID

```cs
public InventorySlot AddItemFromID(string id, int count)
```

Добавляет `count` предметов в слот.

Если предмет не найден — выдаёт предупреждение.

---

# Методы проверки

## HasItemFromID

```cs
public bool HasItemFromID(string id, int count)
```

Проверяет, есть ли `count` предметов в инвентаре.

---

# Методы удаления

## RemoveItemFromID

```cs
public bool RemoveItemFromID(string id, int count)
```

Удаляет `count` предметов.

Если `count` становится 0 — слот очищается.

---

# Пример использования

```cs
InventoryCore inventory = ...;

// Проверка
if(inventory.HasItemFromID("sword001", 1))
{
    // Удаляем один меч
    inventory.RemoveItemFromID("sword001", 1);
}

// Добавление
inventory.AddItemFromID("potion001", 5);
```