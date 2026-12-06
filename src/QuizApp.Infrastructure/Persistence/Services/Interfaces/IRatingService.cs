namespace QuizApp.Infrastructure.Services.Interfaces;

public interface IRatingService
{
    Task RateAsync(Guid quizId, string userId, int score, CancellationToken ct = default);
    Task<double?> GetUserRatingAsync(Guid quizId, string userId, CancellationToken ct = default);
}