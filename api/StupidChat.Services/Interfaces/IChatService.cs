using StupidChat.Models;

namespace StupidChat.Services.Interfaces;

/// <summary>
/// Интерфейс сервиса для работы с чатами
/// </summary>
public interface IChatService
{
    /// <summary>
    /// Создать новый чат
    /// </summary>
    /// <param name="request">Запрос на создание чата</param>
    /// <returns>ID созданного чата</returns>
    int CreateChat(CreateChatRequest request);
    
    /// <summary>
    /// Получить чат по ID
    /// </summary>
    /// <param name="id">ID чата</param>
    /// <returns>Чат или null, если не найден</returns>
    Chat? GetChat(int id);
    
    /// <summary>
    /// Задать вопрос в чате
    /// </summary>
    /// <param name="chatId">ID чата</param>
    /// <param name="request">Запрос с вопросом</param>
    /// <returns>Ответ на вопрос или null, если чат не найден</returns>
    AnswerResponse? AskQuestion(int chatId, AskQuestionRequest request);
}

