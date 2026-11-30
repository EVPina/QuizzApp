using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;

namespace QuizApp.Tests.Domain;

public class QuizTests
{
    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainException()
    {
        // Arrange: preparar los datos
        var emptyTitle = "";
        var description = "Una descripción";
        var category = "Ciencia";
        var creatorId = "user-123";

        // Act + Assert: ejecutar y verificar que lance la excepción
        Assert.Throws<DomainException>(() =>
            Quiz.Create(emptyTitle, description, category, creatorId));
    }

    [Fact]
    public void Create_WithValidData_ReturnsQuizWithZeroRating()
    {
        var quiz = Quiz.Create("Mi Quiz", "Descripción", "Ciencia", "user-123");

        Assert.NotEqual(Guid.Empty, quiz.Id);
        Assert.Equal("Mi Quiz", quiz.Title);
        Assert.Equal(0m, quiz.AverageRating);
        Assert.Equal(0, quiz.RatingCount);
    }

    [Fact]
    public void RecalculateRating_WithScores_UpdatesAverageAndCount()
    {
        var quiz = Quiz.Create("Test", "desc", "cat", "user-123");

        quiz.RecalculateRating(new[] { 5, 4, 3 });

        Assert.Equal(4m, quiz.AverageRating);
        Assert.Equal(3, quiz.RatingCount);
    }

    [Fact]
    public void RecalculateRating_WithEmptyScores_ResetsToZero()
    {
        var quiz = Quiz.Create("Test", "desc", "cat", "user-123");
        quiz.RecalculateRating(new[] { 5, 4 });

        quiz.RecalculateRating(Array.Empty<int>());

        Assert.Equal(0m, quiz.AverageRating);
        Assert.Equal(0, quiz.RatingCount);
    }

    [Fact]
    public void IsOwnedBy_WithDifferentUser_ReturnsFalse()
    {
        var quiz = Quiz.Create("Test", "desc", "cat", "user-123");

        Assert.False(quiz.IsOwnedBy("otro-user"));
        Assert.True(quiz.IsOwnedBy("user-123"));
    }
}