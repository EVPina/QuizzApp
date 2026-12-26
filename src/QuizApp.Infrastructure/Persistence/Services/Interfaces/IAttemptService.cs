using QuizApp.Domain.Entities;

namespace QuizApp.Infrastructure.Services.Interfaces;

public record PlayerRanking(string Email, int TotalScore, int Attempts);

public interface IAttemptService
{
    Task SaveAttemptAsync(Guid quizId, string userId, int score, int maxScore, CancellationToken ct = default);
    Task<IReadOnlyList<PlayerRanking>> GetTopPlayersAsync(int count, CancellationToken ct = default);
    Task<IReadOnlyList<QuizAttempt>> GetByUserAsync(string userId, CancellationToken ct = default);
}