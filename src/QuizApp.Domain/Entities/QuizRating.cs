using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.Entities;

public class QuizRating
{
    public Guid Id { get; private set; }
    public Guid QuizId { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public int Score { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Quiz Quiz { get; private set; } = null!;

    private QuizRating() { }

    public static QuizRating Create(Guid quizId, string userId, int score)
    {
        if (score < 1 || score > 5)
            throw new DomainException("La calificación debe estar entre 1 y 5.");

        return new QuizRating
        {
            Id = Guid.NewGuid(),
            QuizId = quizId,
            UserId = userId,
            Score = score,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateScore(int score)
    {
        if (score < 1 || score > 5)
            throw new DomainException("La calificación debe estar entre 1 y 5.");
        Score = score;
    }
}