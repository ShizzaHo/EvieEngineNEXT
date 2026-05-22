`RuntimeDialogueGraph` — runtime-версия диалогового графа.

Создаётся автоматически через:

```cs
DialogueGraphImporter
```

во время импорта файла:

```text
.einferiadialog
```

Используется системой:

```cs
EinferiaManager
```

во время игры.

---

# Как работает

Editor Graph:

```text
DialogueNode
AnswerNode
ConditionNode
```

автоматически конвертируется в:

```cs
RuntimeDialogueGraph
```

который содержит только runtime-данные.

Из графа удаляется editor-логика.

Остаются только:

- данные диалога;
- связи между нодами;
- ответы;
- функции;
- условия.

Это делает систему быстрее во время игры.

---

# RuntimeDialogueGraph

Основной runtime-контейнер диалога.

```cs
public class RuntimeDialogueGraph
    : ScriptableObject
```

---

## EntryNodeID

```cs
public string EntryNodeID;
```

ID первой ноды.

С неё начинается выполнение диалога.

Назначается автоматически через:

```text
StartNode → первая connected node
```

---

## AllNodes

```cs
public List<RuntimeDialogueNode>
```

Список всех runtime-нод.

Содержит:

```text
Dialogue
Answers
Conditions
External Functions
```

---

# RuntimeDialogueNode

```cs
public class RuntimeDialogueNode
```

Runtime-представление одной ноды.

---

## NodeID

```cs
public string NodeID;
```

Уникальный ID ноды.

Создаётся автоматически:

```cs
Guid.NewGuid()
```

Используется для переходов.

---

## SpeakerName

```cs
public string SpeakerName;
```

Имя персонажа.

Пример:

```text
Guard
```

---

## DialogueText

```cs
public string DialogueText;
```

Текст реплики.

Пример:

```text
Куда идёшь?
```

---

## Avatar

```cs
public Sprite Avatar;
```

Портрет персонажа.

---

# Переходы

## NextNodeID

```cs
public string NextNodeID;
```

Следующая нода.

Используется для:

```text
DialogueNode
ExternalFunctionNode
```

---

## Пример

```text
Guard:
Стой.

↓
NextNodeID

↓

Player:
Что случилось?
```

---

# Ответы

## Answers

```cs
public List<AnswerData>
```

Список вариантов ответа.

Используется:

```text
AnswerNode
```

---

## Пример

```text
1. Да
2. Нет
3. Не знаю
```

---

# External Function

## ExternalFunction

```cs
public string ExternalFunction;
```

Имя внешней функции.

Используется:

```text
ExternalFunctionNode
```

---

## Пример

```text
GiveWeapon
```

Во время выполнения:

```cs
EinferiaManager
    .ExternalFunctionSubscribe(
        "GiveWeapon",
        callback
    );
```

---

# Conditions

## ConditionFunction

```cs
public string ConditionFunction;
```

Имя условия.

---

## ConditionDefault

```cs
public bool ConditionDefault;
```

Значение по умолчанию.

Используется если условие не найдено.

---

## TrueNodeID

```cs
public string TrueNodeID;
```

Переход при:

```cs
true
```

---

## FalseNodeID

```cs
public string FalseNodeID;
```

Переход при:

```cs
false
```

---

## Пример

Условие:

```text
HasWeapon
```

Если:

```cs
true
```

переход:

```text
TrueNodeID
```

Иначе:

```text
FalseNodeID
```

---

# AnswerData

```cs
public class AnswerData
```

Описывает один вариант ответа.

---

## AnswerText

```cs
public string AnswerText;
```

Текст кнопки ответа.

Пример:

```text
Я согласен
```

---

## DestinationNodeID

```cs
public string DestinationNodeID;
```

ID следующей ноды.

Выбирается после нажатия кнопки.

---

# Жизненный цикл runtime графа

```text
.einferiadialog
    ↓
DialogueGraphImporter
    ↓
RuntimeDialogueGraph
    ↓
EinferiaManager.StartDialog()
    ↓
Показ нод
    ↓
Переходы по NodeID
```

---

# Пример структуры

```text
EntryNodeID:
abc123
```

Ноды:

```text
Node 1
(Guard)

"Стой"

↓

Node 2
(Answer)

1. Кто ты?
2. Ладно
```

---

# Пример runtime данных

```cs
RuntimeDialogueNode node =
    new RuntimeDialogueNode()
{
    NodeID = "123",

    SpeakerName = "Guard",

    DialogueText =
        "Стой!",

    NextNodeID =
        "456"
};
```