using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Api.Extensions;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Api.Controllers;

/// <summary>Favoritos de un quiz para el usuario actual.</summary>
[ApiController]
[Route("api/quizzes/{quizId:guid}/favorite")]
[Authorize]
[Produces("application/json")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService) =>
        _favoriteService = favoriteService;

    /// <summary>Marca un quiz como favorito.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Add(Guid quizId, CancellationToken ct)
    {
        await _favoriteService.AddAsync(quizId, User.GetUserId(), ct);
        return NoContent();
    }

    /// <summary>Quita un quiz de favoritos.</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Remove(Guid quizId, CancellationToken ct)
    {
        await _favoriteService.RemoveAsync(quizId, User.GetUserId(), ct);
        return NoContent();
    }

    /// <summary>Indica si el quiz está en favoritos del usuario actual.</summary>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Status(Guid quizId, CancellationToken ct)
    {
        var isFav = await _favoriteService.IsFavoriteAsync(quizId, User.GetUserId(), ct);
        return Ok(new { isFavorite = isFav });
    }
}