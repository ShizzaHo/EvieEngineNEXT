!!!

Зависимости от модулей EvieEngineNEXT: НЕТ

!!!

<hr>

`MessageManager` — это простая система сообщений (Event Bus / Message Bus) для связи объектов без прямых ссылок друг на друга.

Позволяет:

- подписываться на события;
- отписываться;
- отправлять сообщения;
- передавать данные через generic (`T`).

Работает как Singleton через `MessageManager.Instance`.

## Как работает

Система хранит все сообщения в:

```cs
Dictionary<string, Delegate>
```

Где:

- `string` — имя сообщения;
- `Delegate` — список подписчиков (`Action`, `Action<T>`).

Пример:

```
"PlayerDied" -> список методов"DamageTaken" -> список методов с параметром int
```

## Singleton

Доступ к менеджеру:

```cs
MessageManager.Instance
```

В `Awake()` создаётся одна глобальная копия.

```cs
private void Awake(){
    if (Instance == null) {
        Instance = this;    
    }    
    else    
    {        
	    Destroy(gameObject);    
	}
}
```

Если объект уже существует — дубликат удаляется.

## Подписка на сообщение

### Сообщение без параметров

```cs
Subscribe(string message, Action listener)
```

Подписывает метод на событие.

Пример:

```cs
private void OnEnable()  
{  
	MessageManager.Instance.Subscribe(  
		"PlayerDied",  
		OnPlayerDied  
	);  
}  
  
private void OnPlayerDied()  
{  
	Debug.Log("Игрок умер");  
}
```

### Сообщение с параметром

```cs
Subscribe<T>(string message, Action<T> listener)
```

Позволяет получать данные.

Пример:

```cs
private void OnEnable()  
{  
	MessageManager.Instance.Subscribe<int>(  
		"DamageTaken",  
		OnDamageTaken  
	);  
}  
  
private void OnDamageTaken(int damage)  
{  
	Debug.Log($"Получен урон: {damage}");  
}
```

## Отписка

### Без параметров

```cs
Unsubscribe(string message, Action listener)
```

Пример:

```cs
private void OnDisable()  
{  
	MessageManager.Instance.Unsubscribe(  
		"PlayerDied",  
		OnPlayerDied  
	);  
}
```

### С параметром

```cs
Unsubscribe<T>(string message, Action<T> listener)
```

Пример:

```cs
private void OnDisable()  
{  
	MessageManager.Instance.Unsubscribe<int>(  
		"DamageTaken",  
		OnDamageTaken  
	);  
}
```

После удаления последнего слушателя сообщение автоматически удаляется из словаря.

## Отправка сообщений

### Без параметров

```cs
SendMessage(string message)
```

Пример:

```cs
MessageManager.Instance.SendMessage("PlayerDied");
```

Вызовет всех подписчиков `"PlayerDied"`.

---

### С параметром

```cs
SendMessage<T>(string message, T arg)
```

Пример:

```cs
MessageManager.Instance.SendMessage("DamageTaken", 25);
```

Все подписчики получат:

```cs
int damage = 25;
```