namespace QuizApp.Api.DTOs.Quizzes;

/// <summary>Detalle completo de un quiz, incluyendo preguntas y opciones.</summary>
public record QuizDetailDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string CreatorId,
    decimal AverageRating,
    int RatingCount,
    DateTime CreatedAt,
    IReadOnlyList<QuestionDto> Questions);

/// <summary>Pregunta de un quiz.</summary>
public record QuestionDto(
    Guid Id,
    string Text,
    int Order,
    IReadOnlyList<QuestionOptionDto> Options);

/// <summary>Opción de respuesta. No expone cuál es la correcta.</summary>
public record QuestionOptionDto(Guid Id, string Text);