using System.ComponentModel.DataAnnotations;

namespace QuizApp.Api.DTOs.Quizzes;

/// <summary>Datos para actualizar un quiz existente.</summary>
public record UpdateQuizRequest(
    [Required, MaxLength(150)] string Title,
    [MaxLength(1000)] string? Description,
    [Required, MaxLength(50)] string Category);