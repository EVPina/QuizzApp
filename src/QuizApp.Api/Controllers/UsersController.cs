using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Api.DTOs.Favorites;
using QuizApp.Api.Extensions;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Api.Controllers;

/// <summary>Operaciones del usuario autenticado.</summary>
[ApiController]
[Route("api/users")]
[Authorize]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public UsersController(IFavoriteService favoriteService) =>
        _favoriteService = favoriteService;

    /// <summary>Lista los quizzes favoritos del usuario actual.</summary>
    [HttpGet("me/favorites")]
    [ProducesResponseType(typeof(IReadOnlyList<FavoriteQuizDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<FavoriteQuizDto>>> MyFavorites(
        CancellationToken ct)
    {
        var favorites = await _favoriteService.ListWithDatesAsync(User.GetUserId(), ct);
        return Ok(favorites.Select(f => f.Quiz.ToFavorite(f.AddedAt)).ToList());
    }
}