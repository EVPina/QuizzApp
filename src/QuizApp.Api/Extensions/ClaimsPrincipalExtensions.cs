using System.Security.Claims;

namespace QuizApp.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Obtiene el ID del usuario autenticado o lanza 401.</summary>
    public static string GetUserId(this ClaimsPrincipal principal)
    {
        return principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
    }
}