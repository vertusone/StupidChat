using System.ComponentModel.DataAnnotations;

namespace StupidChat.Models;

/// <summary>
/// Модель запроса на добавление вопроса
/// </summary>
public class AskQuestionRequest
{
    [Required(ErrorMessage = "Question is required")]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Question must be between 1 and 1000 characters")]
    public string Question { get; set; } = string.Empty;
}

