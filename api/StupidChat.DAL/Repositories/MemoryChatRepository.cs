using System.Collections.Concurrent;
using StupidChat.DAL.Interfaces;
using StupidChat.Models;

namespace StupidChat.DAL.Repositories;

/// <summary>
/// In-memory реализация репозитория чатов
/// Исправлено: thread-safety через ConcurrentDictionary, убран fake async, исправлен Update
/// </summary>
public class MemoryChatRepository : IChatRepository
{
    private readonly ConcurrentDictionary<int, Chat> _chats = new();
    private int _currentId = 0;
    
    /// <summary>
    /// Получить чат по ID
    /// </summary>
    public Chat? GetById(int id)
    {
        _chats.TryGetValue(id, out var chat);
        return chat;
    }
    
    /// <summary>
    /// Добавить новый чат
    /// Исправлено: используется Interlocked.Increment для thread-safe инкремента ID
    /// </summary>
    public int Add(Chat chat)
    {
        chat.Id = Interlocked.Increment(ref _currentId);
        
        if (!_chats.TryAdd(chat.Id, chat))
        {
            throw new InvalidOperationException($"Failed to add chat with ID {chat.Id}");
        }
        
        return chat.Id;
    }
    
    /// <summary>
    /// Обновить существующий чат
    /// Исправлено: корректное обновление элемента, возвращает bool, добавлена проверка на null
    /// </summary>
    public bool Update(int id, Chat chat)
    {
        if (chat == null)
        {
            throw new ArgumentNullException(nameof(chat));
        }
        
        // Проверяем существование чата перед обновлением
        if (!_chats.ContainsKey(id))
        {
            return false;
        }
        
        // Обновляем существующий элемент (thread-safe операция)
        chat.Id = id; // Гарантируем, что ID не изменится
        _chats[id] = chat;
        
        return true;
    }
}

