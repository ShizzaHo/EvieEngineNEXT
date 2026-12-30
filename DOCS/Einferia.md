# Диалоги Einferia

[Все разделы](README.md)

## Первый диалог

1. В Project выберите **Create → Evie Engine NEXT → Einferia → Создать новый граф диалога**. Откройте файл `.einferiadialog`.
2. Соедините `StartNode → DialogueNode → EndNode`. Заполните имя и реплику. Сохраните граф. Импортёр создаст данные `RuntimeDialogueGraph`.
3. В том же меню создайте библиотеку диалоговых графов. В `Graphs` добавьте запись, назначьте `Runtime Graph` и задайте `Runtime Graph Name = intro`.
4. На отдельный активный объект добавьте `EinferiaManager`. Укажите библиотеку в `Dialogue Graphs`. Назначьте `Dialogue Panel`, два текста TMP для имени и реплики, `Avatar`, `Answer Panel`, контейнер ответов и префаб кнопки с `Button` и дочерним TMP-текстом.
5. Для первой проверки отключите `Is Need Localized`. Запустите разговор из [триггера](Triggers.md) или вызовите метод ниже.

```csharp
EvieEngineNEXT.Einferia.EinferiaManager.Instance.StartDialog("intro");
```

Щелчок ЛКМ завершает печать текста. Следующий щелчок переводит к следующей реплике, если нет вариантов ответа. При выборе ответа переход задаёт кнопка. Менеджер оставляйте активным, даже когда его панели скрыты.

## Добавить развилку

| Узел | Как применять |
|---|---|
| AnswerNode | Заполните тексты вариантов и соедините выходы Choice с продолжением |
| ConditionNode | Укажите имя условия и подключите ветки True и False |
| ExternalFunctionNode | Вызовите действие игры, например выдачу награды |

Для `ConditionNode` с именем `hasKey` зарегистрируйте проверку до начала диалога.

```csharp
var dialogs = EvieEngineNEXT.Einferia.EinferiaManager.Instance;
dialogs.ConditionSubscribe("hasKey", () =>
    EvieEngineNEXT.Managers.DataManager.Instance.TryGetData<bool>("gate.hasKey", out var ok) && ok);
```

При отключении владельца вызовите `ConditionUnsubscribe("hasKey")`. Для действий есть `ExternalFunctionSubscribe` и `ExternalFunctionUnsubscribe`. Укажите одно и то же имя и обработчик. При локализации заполните `Names Table Name` и `Dialogue Table Name`, а в узлах укажите ключи.

**Если разговор сразу заканчивается**, проверьте имя в библиотеке и выход StartNode. Цепочка из более чем 256 автоматических переходов останавливается. Не сохраняйте ID узлов как постоянные ключи, они создаются заново при импорте. Для блокировки движения в разговоре переключайте [состояние игры](State.md) отдельно.

## Исходный код

[EinferiaGraphsLibrary.cs](../EvieEngineNEXT/Einferia/EinferiaGraphsLibrary.cs) · [EinferiaManager.cs](../EvieEngineNEXT/Einferia/EinferiaManager.cs) · [RuntimeDialogueGraph.cs](../EvieEngineNEXT/Einferia/RuntimeDialogueGraph.cs) · [EinferiaDEMO.cs](../EvieEngineNEXT/Einferia/Demo/EinferiaDEMO.cs) · [DialogueGraphIcon.cs](../EvieEngineNEXT/Einferia/Editor/DialogueGraphIcon.cs) · [DialogueGraphImporter.cs](../EvieEngineNEXT/Einferia/Editor/DialogueGraphImporter.cs) · [DialogueNode.cs](../EvieEngineNEXT/Einferia/Editor/DialogueNode.cs) · [Einferia.cs](../EvieEngineNEXT/Einferia/Editor/Einferia.cs)

[К оглавлению](README.md) · Далее — [Запуск демо и управление](Demo.md)
