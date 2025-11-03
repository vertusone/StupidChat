# Рефакторинг StupidChat API

---

## Что было сделано

Проект был разделен на 4 отдельных проекта (слоя):

```
StupidChat.sln
├── StupidChat.Models/      → Модели данных
├── StupidChat.DAL/         → Работа с данными
├── StupidChat.Services/    → Бизнес-логика
└── StupidChat.API/         → Web API контроллеры
```

---

## Исправленные баги

### 1. Ошибка при работе с пустой коллекцией

**Проблема:** Если создать чат и сразу добавить сообщение, приложение падало с ошибкой `NullReferenceException`, потому что коллекция сообщений не была инициализирована.

**Решение:** Добавлена автоматическая инициализация коллекции при создании объекта.

**До:**
```csharp
public class Chat
{
    public int Id { get; set; }
    public string User { get; set; }
    public Dictionary<string, string> Conversation { get; set; }
}
```

**После:**
```csharp
public class Chat
{
    public int Id { get; set; }
    public string User { get; set; } = string.Empty;
    public List<Message> Messages { get; set; } = new();
}
```

---

### 2. race conditions

**Проблема:** Если несколько пользователей одновременно создают чаты, могли возникать конфликты: два чата получали одинаковый ID или данные терялись.

**Решение:** 
- Заменили обычный список на `ConcurrentDictionary` - структуру данных, которая безопасна для многопоточности

**До:**
```csharp
private List<Chat> _chats = new();
private int _id = 0;

chat.Id = _id++;
_chats.Add(chat);
```

**После:**
```csharp
private ConcurrentDictionary<int, Chat> _chats = new();
private int _currentId = 0;

chat.Id = Interlocked.Increment(ref _currentId);
_chats.TryAdd(chat.Id, chat);
```

---

### 3. Асинхронные методы

**Проблема:** Методы были помечены как `async`, но ничего асинхронного в них не происходило.

**Решение:** Убрал `async/await`, так как все операции происходят в памяти и не требуют ожидания.

**До:**
```csharp
public async Task<Chat> GetByIdAsync(int id)
{
    return _chats.FirstOrDefault(c => c.Id == id);
}
```

**После:**
```csharp
public Chat? GetById(int id)
{
    _chats.TryGetValue(id, out var chat);
    return chat;
}
```

---

### 4. Неправильный порядок middleware

**Проблема:** CORS был настроен после контроллеров, из-за чего запросы с фронтенда могли блокироваться.

**Решение:** Изменил порядок.

**До:**
```csharp
app.UseOpenApi().UseSwaggerUi();
app.UseHttpsRedirection();
app.MapControllers();
app.UseCors();
```

**После:**
```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}
app.MapControllers();
```

---

### 5. Обработка ошибок

**Проблема:** Если чат не найден, API возвращал `null` вместо ошибки 404.

**Решение:** Добавлена проверка и возврат правильных HTTP статус-кодов:
- `400 Bad Request` - неверные данные
- `404 Not Found` - чат не найден
- `201 Created` - чат успешно создан (вместо 200)

**До:**
```csharp
[HttpGet("{id}")]
public async Task<ActionResult<Chat>> Get(int id)
{
    return await _repository.GetByIdAsync(id); 
}

[HttpPost("create")]
public async Task<ActionResult<int>> Create([FromBody] Chat chat)
{
    var id = await _repository.AddAsync(chat);
    return id; 
}
```

**После:**
```csharp
[HttpGet("{id}")]
public ActionResult<Chat> GetChat(int id)
{
    if (id <= 0)
    {
        return BadRequest(new { message = "Chat ID must be greater than 0" });
    }
    
    var chat = _chatService.GetChat(id);
    
    if (chat == null)
    {
        return NotFound(new { message = $"Chat with ID {id} not found" });
    }
    
    return Ok(chat);
}

[HttpPost]
public ActionResult<int> CreateChat([FromBody] CreateChatRequest request)
{
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }
    
    var chatId = _chatService.CreateChat(request);
    
    return CreatedAtAction(
        nameof(GetChat),
        new { id = chatId },
        new { id = chatId, message = "Chat created successfully" }
    );  // Возвращает 201 Created с Location header
}
```

---

### 6. Обновление чата

**Проблема:** При обновлении чата происходило удаление старого объекта и добавление нового, что могло привести к ошибкам и потере данных.

**Решение:** Теперь чат обновляется на месте, без удаления. Также добавлена проверка, существует ли чат вообще.

**До:**
```csharp
public async Task Update(int id, Chat chat)
{
    var oldChat = _chats.FirstOrDefault(c => c.Id == id);
    
    _chats.Remove(oldChat);  // Если oldChat == null, будет exception
    
    _chats.Add(chat);        // Теряется исходный порядок элементов
}
```

**После:**
```csharp
public bool Update(int id, Chat chat)
{
    if (chat == null)
    {
        throw new ArgumentNullException(nameof(chat));
    }
    
    if (!_chats.ContainsKey(id))
    {
        return false;  // Чат не найден
    }
    
    chat.Id = id;
    _chats[id] = chat;  // Обновляем
    
    return true;
}
```

---

## Архитектурные улучшения

### Разделение на слои

Проект был разделен на 4 независимых проекта:

1. **StupidChat.Models** - модели данных (Chat, Message, запросы, ответы)
2. **StupidChat.DAL** - работа с данными (репозиторий для сохранения чатов)
3. **StupidChat.Services** - бизнес-логика (создание чатов, обработка вопросов)
4. **StupidChat.API** - веб-контроллеры (HTTP endpoints)

Такое разделение позволяет:
- Легко тестировать каждый слой отдельно
- Заменять реализацию (например, in-memory хранилище на базу данных) без изменения всей системы
- Понятно, где находится каждый кусок кода

### Вынос бизнес-логики из контроллера


### Глобальная обработка ошибок

Добавлен middleware, который автоматически перехватывает все ошибки и возвращает понятный JSON-ответ вместо падения приложения.

### Улучшение модели данных

**Было:** Сообщения хранились в `Dictionary<string, string>` (словарь "вопрос → ответ").

```csharp
public class Chat
{
    public int Id { get; set; }
    public string User { get; set; }
    public Dictionary<string, string> Conversation { get; set; }
}

// Использование:
chat.Conversation[question.Value] = "I don't know";
```

**Стало:** Используется список объектов `Message` с полями:
- `Content` - текст сообщения
- `Type` - тип (вопрос или ответ)
- `Timestamp` - время создания

```csharp
public class Chat
{
    public int Id { get; set; }
    public string User { get; set; } = string.Empty;
    public List<Message> Messages { get; set; } = new();
}

public class Message
{
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
```

Это позволяет:
- Хранить повторяющиеся вопросы (в Dictionary нельзя было задать один и тот же вопрос дважды)
- Сохранять порядок сообщений (в Dictionary порядок не гарантирован)
- Видеть, когда было отправлено каждое сообщение

---

Swagger UI (документация API) доступен только в режиме разработки: `https://localhost:5298/swagger`