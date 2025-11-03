using System.ComponentModel.DataAnnotations;

namespace StupidChat.Models;

/// <summary>
/// Модель чата
/// Исправлено: добавлена инициализация Messages для предотвращения NullReferenceException
/// </summary>
public class Chat
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "User name is required")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "User name must be between 1 and 100 characters")]
    public string User { get; set; } = string.Empty;
    
    /// <summary>
    /// Исправлено: добавлена инициализация для предотвращения NullReferenceException
    /// </summary>
    public List<Message> Messages { get; set; } = new();
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

