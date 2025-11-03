using Microsoft.AspNetCore.Mvc;
using StupidChat.Models;
using StupidChat.Services.Interfaces;

namespace StupidChat.API.Controllers;

/// <summary>
/// Контроллер для работы с чатами
/// Исправлено: обработка ошибок, правильные HTTP статус-коды
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ChatsController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly ILogger<ChatsController> _logger;

    public ChatsController(IChatService chatService, ILogger<ChatsController> logger)
    {
        _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Получить чат по ID
    /// Исправлено: обработка случая когда чат не найден (404)
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Chat), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Chat> GetChat(int id)
    {
        // Валидация ID
        if (id <= 0)
        {
            _logger.LogWarning("Get chat request with invalid ID: {ChatId}", id);
            return BadRequest(new { message = "Chat ID must be greater than 0" });
        }

        var chat = _chatService.GetChat(id);

        // ИСПРАВЛЕНО: Теперь возвращаем 404 вместо null
        if (chat == null)
        {
            _logger.LogInformation("Chat with ID {ChatId} not found", id);
            return NotFound(new { message = $"Chat with ID {id} not found" });
        }

        return Ok(chat);
    }

    /// <summary>
    /// Создать новый чат
    /// Исправлено: возвращает CreatedAtAction с Location header
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<int> CreateChat([FromBody] CreateChatRequest request)
    {
        // Автоматическая валидация через Data Annotations
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Create chat request with invalid model state");
            return BadRequest(ModelState);
        }

        var chatId = _chatService.CreateChat(request);

        _logger.LogInformation("Successfully created chat with ID {ChatId}", chatId);

        // ИСПРАВЛЕНО: Возвращаем CreatedAtAction с правильным Location header
        return CreatedAtAction(
            nameof(GetChat),
            new { id = chatId },
            new { id = chatId, message = "Chat created successfully" }
        );
    }

    /// <summary>
    /// Задать вопрос в чате
    /// </summary>
    [HttpPost("{id}/ask")]
    [ProducesResponseType(typeof(AnswerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<AnswerResponse> AskQuestion(int id, [FromBody] AskQuestionRequest request)
    {
        // Валидация ID
        if (id <= 0)
        {
            _logger.LogWarning("Ask question request with invalid chat ID: {ChatId}", id);
            return BadRequest(new { message = "Chat ID must be greater than 0" });
        }

        // Автоматическая валидация через Data Annotations
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Ask question request with invalid model state for chat {ChatId}", id);
            return BadRequest(ModelState);
        }

        // РЕФАКТОРИНГ: Вся бизнес-логика теперь в сервисе
        var answer = _chatService.AskQuestion(id, request);

        if (answer == null)
        {
            _logger.LogInformation("Attempted to ask question in non-existent chat {ChatId}", id);
            return NotFound(new { message = $"Chat with ID {id} not found" });
        }

        return Ok(answer);
    }
}
