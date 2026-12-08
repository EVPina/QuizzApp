namespace QuizApp.Api.DTOs.Favorites;

/// <summary>Quiz dentro de la lista de favoritos del usuario.</summary>
public record FavoriteQuizDto(
    Guid Id,
    string Title,
    string Category,
    decimal AverageRating,
    int RatingCount,
    DateTime AddedAt);