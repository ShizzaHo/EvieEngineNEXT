`EinferiaGraphsLibrary` — библиотека runtime-диалогов.

Позволяет хранить несколько:

```cs
RuntimeDialogueGraph
```

в одном месте.

Используется системой:

```cs
EinferiaManager
```

для поиска диалогов по имени.

---

# Как работает

`EinferiaManager` не ищет графы напрямую.

Вместо этого используются библиотеки:

```text
EinferiaGraphsLibrary
```

которые содержат список графов.

Поиск выполняется через:

```cs
RuntimeGraphName
```

---

# Создание

Создать библиотеку можно через:

```text
ПКМ
→ Create
→ Evie Engine NEXT
→ Einferia
→ Создать библиотеку диалоговых графов
```

---

# EinferiaGraphsLibrary

Основной ScriptableObject.

```cs
public class
EinferiaGraphsLibrary
    : ScriptableObject
```

---

## Graphs

```cs
public List<
    EinferiaGraphItemLib
>
```

Список диалогов.

---

# EinferiaGraphItemLib

Описывает один runtime-диалог.

---

## RuntimeGraph

```cs
public RuntimeDialogueGraph
```

Ссылка на runtime-граф.

---

## RuntimeGraphName

```cs
public string RuntimeGraphName;
```

Имя диалога.

Используется для запуска:

```cs
StartDialog()
```

---

# Пример

Допустим библиотека содержит:

```text
IntroDialogue
ShopDialogue
QuestDialogue
```

---

## Настройка

```text
RuntimeGraphName:
IntroDialogue
```

```text
RuntimeGraph:
IntroGraph
```

---

# Использование

Запуск:

```cs
EinferiaManager.Instance
    .StartDialog(
        "IntroDialogue"
    );
```

Система:

1. Найдёт библиотеку;
2. Найдёт граф;
3. Загрузит runtime graph;
4. Начнёт диалог.

---

# Пример структуры

```text
Library
│
├── IntroDialogue
│   └── IntroGraph
│
├── ShopDialogue
│   └── ShopGraph
│
└── QuestDialogue
    └── QuestGraph
```