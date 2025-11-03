namespace StupidChat.Models;

/// <summary>
/// Модель ответа на вопрос
/// </summary>
public class AnswerResponse
{
    public string Answer { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

