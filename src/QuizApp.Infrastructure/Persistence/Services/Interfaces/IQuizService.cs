using QuizApp.Domain.Entities;

namespace QuizApp.Infrastructure.Services.Interfaces;

public interface IQuizService
{
    Task<Quiz?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<Quiz> Items, int Total)> SearchAsync(
        string? search, string? category, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<Quiz>> GetTopAsync(int count, CancellationToken ct = default);
    Task<Quiz> CreateAsync(string title, string description, string category,
        string creatorId, CancellationToken ct = default);
    Task UpdateAsync(Guid id, string title, string description, string category,
        string userId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken ct = default);

    Task<Quiz> CreateFullQuizAsync(string title, string description, string category, string creatorId, 
        List<(string Text, List<(string Text, bool IsCorrect)> Options)> questions, CancellationToken ct = default);

    Task<IReadOnlyList<Quiz>> GetByCreatorAsync(string userId, CancellationToken ct = default);

    Task UpdateFullQuizAsync(Guid id, string title, string description, string category, string userId,
        List<(string Text, List<(string Text, bool IsCorrect)> Options)> questions, CancellationToken ct = default);
}