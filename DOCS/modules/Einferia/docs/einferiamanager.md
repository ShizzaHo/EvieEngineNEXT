`EinferiaManager` — runtime система диалогов.

Позволяет:

- запускать диалоги;
- показывать UI;
- обрабатывать ответы игрока;
- вызывать внешние функции;
- проверять условия;
- использовать typewriter effect;
- локализовать текст.

---

# Singleton

```cs
public static EinferiaManager Instance;
```

Доступ к менеджеру через `Instance`.

---

# Dialogue Graphs

```cs
public EinferiaGraphsLibrary[] DialogueGraphs;
```

Содержит библиотеки диалогов для поиска по имени.

---

# Runtime Variables

```cs
RuntimeDialogueGraph _currentRuntimeGraph;
RuntimeDialogueNode _currentNode;
Dictionary<string, RuntimeDialogueNode> _nodeLookup;
```

Используются для хранения состояния текущего диалога.

---

# UI Components

```cs
GameObject DialoguePanel;
TMP_Text SpeakerNameText;
TMP_Text DialogueText;
Image Avatar;

GameObject AnswerPanel;
GameObject AnswerButtonPrefab;
Transform AnswerButtonContainer;
```

Используются для показа диалога и ответов.

---

# Запуск диалога

## StartDialog

```cs
public void StartDialog(string dialogueName)
```

Находит runtime-graph по имени и запускает диалог.

### Логика

1. Находит граф в библиотеках.
2. Строит lookup по NodeID.
3. Вызывает `ShowNode(EntryNodeID)`.

---

# Показ ноды

## ShowNode

```cs
private void ShowNode(string nodeID)
```

Обрабатывает текущую ноду:

- ExternalFunctionNode → вызов функции;
- ConditionNode → проверка условия, выбор ветки;
- DialogueNode → показ текста, аватара и кнопок.

---

# Ответы игрока

## CreateAnswers

```cs
private void CreateAnswers()
```

Создаёт кнопки ответов динамически.

## ClearAnswerButtons

```cs
private void ClearAnswerButtons()
```

Удаляет старые кнопки.

---

# Внешние функции

## ExternalFunctionSubscribe

```cs
public void ExternalFunctionSubscribe(string functionName, Action callback)
```

Подписка на функцию, вызываемую из ноды.

## ExternalFunctionUnsubscribe

```cs
public void ExternalFunctionUnsubscribe(string functionName, Action callback)
```

Отписка от функции.

## InvokeExternalFunction

```cs
private void InvokeExternalFunction(string functionName)
```

Вызывает функцию по имени.

---

# Conditions

## ConditionSubscribe

```cs
public void ConditionSubscribe(string functionName, Func<bool> callback)
```

Подписка на условие.

## ConditionUnsubscribe

```cs
public void ConditionUnsubscribe(string functionName)
```

Удаляет условие.

## InvokeCondition

```cs
private bool InvokeCondition(string functionName, bool defaultValue)
```

Проверка условия с дефолтом.

---

# TypeWriter

- `useTypeWriter` — включение эффекта печати.
- `typeSpeed` — скорость печати.

### Методы

- `TypeWriter()` — корутина печати текста;
- `SkipTyping()` — завершает печать сразу;
- `StopTypingCoroutine()` — останавливает корутину.

---

# Локализация

- `isNeedLocalized` — включение локализации.
- `namesTableName` — таблица имён;
- `dialogueTableName` — таблица диалогов.

### Методы

- `SetTextFormatted()` — форматирует текст через локализацию;
- `GetLocalizedText()` — возвращает локализованный текст.