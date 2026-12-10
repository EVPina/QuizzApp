using System.ComponentModel.DataAnnotations;

namespace QuizApp.Api.DTOs.Quizzes;

public record CreateQuizRequest(
    [Required, MaxLength(150)] string Title,
    [MaxLength(1000)] string? Description,
    [Required, MaxLength(50)] string Category,
    [Required, MinLength(1)] List<CreateQuestionRequest> Questions
);

public record CreateQuestionRequest(
    [Required, MaxLength(500)] string Text,
    [Required, MinLength(2)] List<CreateOptionRequest> Options
);

public record CreateOptionRequest(
    [Required, MaxLength(300)] string Text,
    bool IsCorrect
);