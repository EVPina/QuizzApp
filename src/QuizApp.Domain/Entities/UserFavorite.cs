namespace QuizApp.Domain.Entities;

public class UserFavorite
{
    public Guid Id { get; private set; }
    public Guid QuizId { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public Quiz Quiz { get; private set; } = null!;

    private UserFavorite() { }

    public static UserFavorite Create(Guid quizId, string userId)
    {
        return new UserFavorite
        {
            Id = Guid.NewGuid(),
            QuizId = quizId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
    }
}