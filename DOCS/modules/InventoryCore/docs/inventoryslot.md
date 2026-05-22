`InventorySlot` — структура для хранения предмета в инвентаре.

Позволяет хранить:

- ID предмета;
- количество экземпляров.

---

# Свойства

## itemID

```cs
public string itemID;
```

ID предмета, соответствует `GameItem.id`.

---

## count

```cs
public int count;
```

Количество предметов в слоте.

---

# Наследование

## InventorySlotTest

```cs
public class InventorySlotTest : InventorySlot
```

Добавляет дополнительные счётчики:

```cs
public int count2;
public int count3;
```

Используется для тестирования или расширения слота.

---

# Пример

```cs
InventorySlot slot = new InventorySlot();
slot.itemID = "sword001";
slot.count = 1;

InventorySlotTest testSlot = new InventorySlotTest();
testSlot.itemID = "potion001";
testSlot.count = 5;
testSlot.count2 = 2;
testSlot.count3 = 0;
```