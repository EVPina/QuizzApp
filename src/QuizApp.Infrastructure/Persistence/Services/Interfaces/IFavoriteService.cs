using QuizApp.Domain.Entities;

namespace QuizApp.Infrastructure.Services.Interfaces;

public interface IFavoriteService
{
    Task AddAsync(Guid quizId, string userId, CancellationToken ct = default);
    Task RemoveAsync(Guid quizId, string userId, CancellationToken ct = default);
    Task<IReadOnlyList<Quiz>> ListAsync(string userId, CancellationToken ct = default);
    Task<bool> IsFavoriteAsync(Guid quizId, string userId, CancellationToken ct = default);
    Task<IReadOnlyList<(Quiz Quiz, DateTime AddedAt)>> ListWithDatesAsync(
        string userId, CancellationToken ct = default);
}