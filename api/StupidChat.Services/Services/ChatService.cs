using Microsoft.Extensions.Logging;
using StupidChat.DAL.Interfaces;
using StupidChat.Models;
using StupidChat.Models.Enums;
using StupidChat.Services.Interfaces;

namespace StupidChat.Services.Services;

/// <summary>
/// Реализация сервиса для работы с чатами
/// РЕФАКТОРИНГ: Вся бизнес-логика из контроллера перенесена сюда
/// </summary>
public class ChatService : IChatService
{
    private readonly IChatRepository _repository;
    private readonly ILogger<ChatService> _logger;
    
    public ChatService(IChatRepository repository, ILogger<ChatService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    /// <summary>
    /// Создать новый чат
    /// ДОБАВЛЕНО: Валидация и логирование
    /// </summary>
    public int CreateChat(CreateChatRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }
        
        if (string.IsNullOrWhiteSpace(request.User))
        {
            throw new ArgumentException("User name cannot be empty", nameof(request));
        }
        
        var chat = new Chat
        {
            User = request.User.Trim(),
            Messages = new List<Message>(),
            CreatedAt = DateTime.UtcNow
        };
        
        var chatId = _repository.Add(chat);
        
        _logger.LogInformation("Created new chat with ID {ChatId} for user {UserName}", chatId, chat.User);
        
        return chatId;
    }
    
    /// <summary>
    /// Получить чат по ID
    /// </summary>
    public Chat? GetChat(int id)
    {
        if (id <= 0)
        {
            _logger.LogWarning("Attempted to get chat with invalid ID: {ChatId}", id);
            return null;
        }
        
        var chat = _repository.GetById(id);
        
        if (chat == null)
        {
            _logger.LogWarning("Chat with ID {ChatId} not found", id);
        }
        
        return chat;
    }
    
    /// <summary>
    /// Задать вопрос в чате
    /// ДОБАВЛЕНО: 
    /// - Добавлена валидация
    /// - Добавлено логирование
    /// - Правильная работа с Message объектами вместо Dictionary
    /// </summary>
    public AnswerResponse? AskQuestion(int chatId, AskQuestionRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }
        
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            throw new ArgumentException("Question cannot be empty", nameof(request));
        }
        
        var chat = _repository.GetById(chatId);
        
        if (chat == null)
        {
            _logger.LogWarning("Attempted to ask question in non-existent chat {ChatId}", chatId);
            return null;
        }
        
        // Добавляем вопрос пользователя в историю
        var questionMessage = new Message
        {
            Content = request.Question.Trim(),
            Type = MessageType.Question,
            Timestamp = DateTime.UtcNow
        };
        
        chat.Messages.Add(questionMessage);
        
        // Генерируем ответ 
        var answerText = "I don't know";
        var answerTimestamp = DateTime.UtcNow;
        
        // Добавляем ответ в историю
        var answerMessage = new Message
        {
            Content = answerText,
            Type = MessageType.Answer,
            Timestamp = answerTimestamp
        };
        
        chat.Messages.Add(answerMessage);
        
        // Сохраняем обновленный чат
        var updated = _repository.Update(chatId, chat);
        
        if (!updated)
        {
            _logger.LogError("Failed to update chat {ChatId} after adding question/answer", chatId);
            return null;
        }
        
        _logger.LogInformation(
            "Question asked in chat {ChatId}: {Question}, Answer: {Answer}", 
            chatId, 
            questionMessage.Content, 
            answerText
        );
        
        return new AnswerResponse
        {
            Answer = answerText,
            Timestamp = answerTimestamp
        };
    }
}

