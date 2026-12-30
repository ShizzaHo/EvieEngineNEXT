# События между компонентами

[Все разделы](README.md)

`MessageManager` нужен, когда один объект сообщает о событии, а другие на него реагируют. Например, игрок подбирает монеты и интерфейс обновляет счётчик. Для текущего режима игры используйте [StateManager](State.md).

## Подписаться на новое значение

Добавьте `MessageManager` на сцену. В этом примере назначьте ссылку `bus` через Inspector. Так подписка в `OnEnable` не зависит от порядка вызова `Awake` у двух объектов.

```csharp
using UnityEngine;
using EvieEngineNEXT.Managers;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] private MessageManager bus;
    private void OnEnable() => bus.Subscribe<int>("coins.changed", Show);
    private void OnDisable()
    {
        if (bus) bus.Unsubscribe<int>("coins.changed", Show);
    }
    private void Show(int total) => Debug.Log(total);
}
```

Из другого компонента после инициализации вызовите `MessageManager.Instance.SendMessage<int>("coins.changed", 15)`. В Console должно появиться число 15.

Для события без параметров используйте `Subscribe`, `SendMessage` и `Unsubscribe` без типа. Один ключ должен соответствовать одной сигнатуре. Сообщения не сохраняются для будущих подписчиков. После смены сцены проверьте наличие менеджера и подписок.

**Если уведомление приходит дважды**, проверьте симметрию подписки и отписки. Используйте тот же метод, который передавали при подписке.

## Исходный код

[MessageManager.cs](../EvieEngineNEXT/Managers/MessageManager/Runtime/MessageManager.cs)

[К оглавлению](README.md) · Далее — [Плавная смена сцен](Scenes.md)
