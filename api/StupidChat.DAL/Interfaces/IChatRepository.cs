using StupidChat.Models;

namespace StupidChat.DAL.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с чатами
/// Исправлено: убран fake async, методы синхронные
/// </summary>
public interface IChatRepository
{
    /// <summary>
    /// Получить чат по идентификатору
    /// </summary>
    /// <param name="id">ID чата</param>
    /// <returns>Объект чата или null, если не найден</returns>
    Chat? GetById(int id);
    
    /// <summary>
    /// Добавить новый чат
    /// </summary>
    /// <param name="chat">Объект чата для добавления</param>
    /// <returns>ID созданного чата</returns>
    int Add(Chat chat);
    
    /// <summary>
    /// Обновить существующий чат
    /// Исправлено: возвращает bool для индикации успеха/неудачи
    /// </summary>
    /// <param name="id">ID чата</param>
    /// <param name="chat">Обновленный объект чата</param>
    /// <returns>true если обновление успешно, false если чат не найден</returns>
    bool Update(int id, Chat chat);
}

