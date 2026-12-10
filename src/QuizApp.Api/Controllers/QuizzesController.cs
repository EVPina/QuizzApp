using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Api.DTOs.Common;
using QuizApp.Api.DTOs.Quizzes;
using QuizApp.Api.Extensions;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Api.Controllers;

/// <summary>Operaciones sobre quizzes.</summary>
[ApiController]
[Route("api/quizzes")]
[Produces("application/json")]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizzesController(IQuizService quizService) => _quizService = quizService;

    /// <summary>Busca quizzes con filtros opcionales y paginación.</summary>
    /// <param name="search">Texto a buscar en título o descripción.</param>
    /// <param name="category">Categoría exacta.</param>
    /// <param name="page">Página (1-based).</param>
    /// <param name="pageSize">Tamaño de página (1–50).</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<QuizListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<QuizListItemDto>>> Search(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var (items, total) = await _quizService.SearchAsync(search, category, page, pageSize, ct);
        return Ok(new PagedResult<QuizListItemDto>(
            items.Select(q => q.ToListItem()).ToList(), total, page, pageSize));
    }

    /// <summary>Devuelve el ranking de los quizzes mejor calificados.</summary>
    /// <param name="count">Cantidad máxima de resultados (1–50).</param>
    [HttpGet("top")]
    [ProducesResponseType(typeof(IReadOnlyList<QuizListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuizListItemDto>>> Top(
        [FromQuery] int count = 10, CancellationToken ct = default)
    {
        var items = await _quizService.GetTopAsync(count, ct);
        return Ok(items.Select(q => q.ToListItem()).ToList());
    }

    /// <summary>Obtiene el detalle de un quiz por su ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(QuizDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuizDetailDto>> GetById(Guid id, CancellationToken ct)
    {
        var quiz = await _quizService.GetByIdAsync(id, ct);
        return quiz is null ? NotFound() : Ok(quiz.ToDetail());
    }

    /// <summary>Crea un nuevo quiz. Requiere autenticación.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(QuizDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<QuizDetailDto>> Create(
        CreateQuizRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();

        // Mapeamos el DTO al formato que espera el servicio
        var questionsData = request.Questions.Select(q => (
            q.Text,
            q.Options.Select(o => (o.Text, o.IsCorrect)).ToList()
        )).ToList();

        var quiz = await _quizService.CreateFullQuizAsync(
            request.Title,
            request.Description ?? string.Empty,
            request.Category,
            userId,
            questionsData,
            ct);

        // Recargamos el quiz con las preguntas para devolverlo completo
        var createdQuiz = await _quizService.GetByIdAsync(quiz.Id, ct);
        
        return CreatedAtAction(nameof(GetById), new { id = quiz.Id }, createdQuiz!.ToDetail());
    }

    /// <summary>Actualiza un quiz existente. Solo el creador puede hacerlo.</summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(
        Guid id, UpdateQuizRequest request, CancellationToken ct)
    {
        await _quizService.UpdateAsync(id, request.Title,
            request.Description ?? string.Empty, request.Category, User.GetUserId(), ct);
        return NoContent();
    }

    /// <summary>Elimina un quiz. Solo el creador puede hacerlo.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _quizService.DeleteAsync(id, User.GetUserId(), ct);
        return NoContent();
    }
}