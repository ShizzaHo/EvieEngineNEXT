`Einferia` — графовая система диалогов для создания нелинейных диалогов через визуальный редактор.

Позволяет:

- создавать графы диалогов;
- соединять ноды;
- делать развилки;
- вызывать внешние функции;
- использовать условия;
- компилировать граф в runtime-формат;
- запускать диалоги в игре.

Каждый диалог хранится как отдельный файл:

```text
.einferiadialog
```

---

# Как работает

Система разделена на две части:

## Editor Graph

Граф, который создаётся в редакторе.

Используется только для визуального редактирования.

Содержит:

```text
StartNode
DialogueNode
AnswerNode
ConditionNode
ExternalFunctionNode
EndNode
```

---

## Runtime Graph

Во время импорта граф автоматически компилируется в:

```cs
RuntimeDialogueGraph
```

Он содержит уже готовые данные для игры:

```text
текст
аватар
связи между нодами
ответы
условия
функции
```

---

# Формат файла

Расширение графа:

```text
.einferiadialog
```

Определяется через:

```cs
public const string AssetExtension =
    "einferiadialog";
```

---

# Создание графа

Создать новый граф можно через:

```text
ПКМ в Project
→ Create
→ Evie Engine NEXT
→ Einferia
→ Создать новый граф диалога
```

Внутри вызывается:

```cs
GraphDatabase
    .PromptInProjectBrowserToCreateNewAsset
        <Einferia>();
```

---

# Einferia

Основной класс графа.

```cs
public class Einferia : Graph
```

Наследуется от:

```cs
Graph
```

из:

```text
Unity Graph Toolkit
```

---

## Graph Attribute

```cs
[Graph(AssetExtension)]
```

Регистрирует граф в системе Unity.

Позволяет Unity понимать:

```text
.einferiadialog
```

как граф Einferia.

---

## AssetExtension

```cs
public const string AssetExtension
```

Расширение файлов графа.

Значение:

```text
einferiadialog
```

---

## CreateAssetFile()

```cs
CreateAssetFile()
```

Создаёт новый файл графа.

Используется только Editor.

---

# Жизненный цикл диалога

```text
Создание графа
    ↓
Настройка нод
    ↓
Сохранение .einferiadialog
    ↓
DialogueGraphImporter
    ↓
RuntimeDialogueGraph
    ↓
EinferiaManager.StartDialog()
    ↓
Диалог в игре
```