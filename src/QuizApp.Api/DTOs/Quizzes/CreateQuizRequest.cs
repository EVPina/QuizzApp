using System.ComponentModel.DataAnnotations;

namespace QuizApp.Api.DTOs.Quizzes;

/// <summary>Datos para crear un nuevo quiz.</summary>
public record CreateQuizRequest(
    [Required, MaxLength(150)] string Title,
    [MaxLength(1000)] string? Description,
    [Required, MaxLength(50)] string Category);