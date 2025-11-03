using System.ComponentModel.DataAnnotations;

namespace StupidChat.Models;

/// <summary>
/// Модель запроса на создание чата
/// </summary>
public class CreateChatRequest
{
    [Required(ErrorMessage = "User name is required")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "User name must be between 1 and 100 characters")]
    public string User { get; set; } = string.Empty;
}

