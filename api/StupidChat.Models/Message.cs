using System.ComponentModel.DataAnnotations;
using StupidChat.Models.Enums;

namespace StupidChat.Models;

/// <summary>
/// Модель сообщения в чате
/// </summary>
public class Message
{
    [Required(ErrorMessage = "Message content is required")]
    [StringLength(1000, ErrorMessage = "Message content cannot exceed 1000 characters")]
    public string Content { get; set; } = string.Empty;
    
    public MessageType Type { get; set; }
    
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

