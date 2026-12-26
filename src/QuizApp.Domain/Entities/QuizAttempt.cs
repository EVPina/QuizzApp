using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.Entities;

public class QuizAttempt
{
    public Guid Id { get; private set; }
    public Guid QuizId { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public int Score { get; private set; }
    public int MaxScore { get; private set; }
    public DateTime CompletedAt { get; private set; }

    public Quiz Quiz { get; private set; } = null!;

    private QuizAttempt() { }

    public static QuizAttempt Create(Guid quizId, string userId, int score, int maxScore)
    {
        if (score < 0) throw new DomainException("El puntaje no puede ser negativo.");
        if (maxScore <= 0) throw new DomainException("El puntaje máximo debe ser mayor que cero.");

        return new QuizAttempt
        {
            Id = Guid.NewGuid(),
            QuizId = quizId,
            UserId = userId,
            Score = score,
            MaxScore = maxScore,
            CompletedAt = DateTime.UtcNow
        };
    }
}