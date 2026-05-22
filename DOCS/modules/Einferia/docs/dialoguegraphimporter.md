`DialogueGraphImporter` — импортёр графов `.einferiadialog` в runtime-формат.

Позволяет автоматически:

- создать `RuntimeDialogueGraph`;
- присвоить уникальные ID нодам;
- сконвертировать все ноды (`DialogueNode`, `AnswerNode`, `ConditionNode`, `ExternalFunctionNode`) в runtime-формат;
- сохранить готовый объект в ассет.

---

# Как работает

1. Загружает editor graph через:

```cs
GraphDatabase.LoadGraphForImporter<Einferia>()
```

2. Создаёт пустой `RuntimeDialogueGraph`.

3. Генерирует `Guid` для каждой ноды.

4. Определяет `EntryNodeID` через StartNode.

5. Преобразует каждую ноду:

- `DialogueNode` → `RuntimeDialogueNode` (Speaker, Dialogue, Avatar, NextNode)
- `AnswerNode` → `RuntimeDialogueNode` (Answers)
- `ExternalFunctionNode` → `RuntimeDialogueNode` (ExternalFunction, NextNode)
- `ConditionNode` → `RuntimeDialogueNode` (ConditionFunction, Default, True/False IDs)

6. Добавляет runtime graph в ассет:

```cs
ctx.AddObjectToAsset("RuntimeData", runtimeGraph);
ctx.SetMainObject(runtimeGraph);
```

---

# Методы

## OnImportAsset

```cs
public override void OnImportAsset(
    AssetImportContext ctx
)
```

Вызывается Unity автоматически при импорте файла:

```text
*.einferiadialog
```

### Параметры

- `ctx` — контекст импорта.

---

## GetPortValue<T>

```cs
private T GetPortValue<T>(IPort port)
```

Возвращает значение из порта:

- если порт подключён к `IVariableNode` — берёт defaultValue;
- иначе — берёт value порта.

---

# Примеры

```cs
RuntimeDialogueGraph runtimeGraph =
    ScriptableObject.CreateInstance<RuntimeDialogueGraph>();
```

Конвертация диалога:

```cs
ProcessDialogueNode(dialogueNode, runtimeNode, nodeIDMap);
```

Конвертация ответов:

```cs
ProcessChoiceNode(answerNode, runtimeNode, nodeIDMap);
```

Конвертация внешних функций:

```cs
ProcessExternalFunctionNode(externalFunction, runtimeNode, nodeIDMap);
```

Конвертация условий:

```cs
ProcessConditionNode(conditionNode, runtimeNode, nodeIDMap);
```

---

# Жизненный цикл импорта

```text
.einferiadialog
    ↓
Unity
        вызов OnImportAsset()
    ↓
RuntimeDialogueGraph
    ↓
EinferiaManager
```