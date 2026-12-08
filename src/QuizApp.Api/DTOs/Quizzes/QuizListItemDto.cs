namespace QuizApp.Api.DTOs.Quizzes;

/// <summary>Representación resumida de un quiz para listados y ranking.</summary>
public record QuizListItemDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    decimal AverageRating,
    int RatingCount,
    DateTime CreatedAt);