using System.ComponentModel.DataAnnotations;

namespace QuizApp.Api.DTOs.Ratings;

/// <summary>Calificación de un quiz (1 a 5).</summary>
public record RateQuizRequest(
    [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5.")] int Score);