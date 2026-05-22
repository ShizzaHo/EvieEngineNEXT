Ноды — основные строительные блоки диалогового графа.

Каждая нода отвечает за определённую логику.

В системе доступны:

- `StartNode`
- `EndNode`
- `DialogueNode`
- `AnswerNode`
- `ExternalFunctionNode`
- `ConditionNode`

---

# Как работают порты

Ноды используют:

```cs
OnDefinePorts(
    IPortDefinitionContext context
)
```

Через него создаются:

```text
Input Port
Output Port
```

---

## Input Port

Входное соединение.

Пример:

```text
Диалог приходит в ноду
```

Создание:

```cs
context.AddInputPort(
    "in"
).Build();
```

---

## Output Port

Выходное соединение.

Пример:

```text
Следующая нода
```

Создание:

```cs
context.AddOutputPort(
    "out"
).Build();
```

---

# StartNode

```cs
public class StartNode : Node
```

Начальная точка диалога.

С неё начинается выполнение графа.

---

## Порты

### Output

```text
out
```

Переход к первой ноде.

---

## Использование

Граф должен содержать:

```text
1 StartNode
```

---

# EndNode

```cs
public class EndNode : Node
```

Конец диалога.

Останавливает выполнение.

---

## Порты

### Input

```text
in
```

---

## Использование

Когда выполнение доходит сюда:

```text
диалог завершается
```

---

# DialogueNode

```cs
public class DialogueNode : Node
```

Обычная реплика персонажа.

Показывает:

- имя;
- текст;
- аватар.

После завершения переходит дальше.

---

## Порты

### Input

```text
in
```

---

### Output

```text
out
```

---

### Name

```cs
string
```

Имя говорящего.

---

### Dialogue

```cs
string
```

Текст диалога.

---

### Avatar

```cs
Sprite
```

Портрет персонажа.

---

## Пример

```text
Имя:
Guard

Текст:
Ты кто такой?

Avatar:
GuardIcon
```

---

# AnswerNode

```cs
public class AnswerNode : Node
```

Нода выбора ответа.

Позволяет игроку выбирать вариант диалога.

---

## Особенность

Количество ответов:

```text
динамическое
```

Создаётся через:

```cs
portCount
```

---

## Порты

### Input

```text
in
```

---

### Speaker

```text
Имя говорящего
```

---

### Dialogue

```text
Текст реплики
```

---

### Avatar

```text
Аватар
```

---

### Choice Text X

```text
Текст варианта ответа
```

Например:

```text
Choice Text 0
Choice Text 1
Choice Text 2
```

---

### Choice X

Выход выбранного варианта.

Например:

```text
Choice 0
Choice 1
Choice 2
```

Каждый выход ведёт в свою ноду.

---

## Пример

```text
Ты согласен?

1. Да
2. Нет
3. Кто ты вообще?
```

Каждый ответ ведёт в отдельную ветку.

---

# ExternalFunctionNode

```cs
public class ExternalFunctionNode : Node
```

Позволяет вызвать код игры прямо из диалога.

Например:

```text
выдать предмет
запустить квест
открыть дверь
начать катсцену
```

---

## Порты

### Input

```text
in
```

---

### Output

```text
out
```

---

### Function Name

```cs
string
```

Имя функции.

---

## Пример

```text
GiveWeapon
```

Во время выполнения вызовется:

```cs
ExternalFunctionSubscribe(
    "GiveWeapon",
    callback
)
```

---

# ConditionNode

```cs
public class ConditionNode : Node
```

Условная нода.

Позволяет создавать:

```text
ветвления
```

в зависимости от условий.

---

## Пример

```text
Есть ключ?
```

### TRUE

Игрок проходит дальше.

### FALSE

Показывается другая ветка.

---

## Порты

### Input

```text
in
```

---

### Function Name

```cs
string
```

Имя условия.

---

### Default Value

```cs
bool
```

Используется если условие не найдено.

---

### True

Выход при:

```text
true
```

---

### False

Выход при:

```text
false
```

---

## Пример

```text
HasKey
```

Подписка:

```cs
EinferiaManager.Instance
    .ConditionSubscribe(
        "HasKey",
        () => player.HasKey
    );
```

Если:

```cs
true
```

переход:

```text
True
```

иначе:

```text
False
```