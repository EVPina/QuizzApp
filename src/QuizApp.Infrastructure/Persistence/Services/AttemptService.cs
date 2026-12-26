using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class AttemptService : IAttemptService
{
    private readonly IDbContextFactory<QuizDbContext> _dbFactory;

    public AttemptService(IDbContextFactory<QuizDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task SaveAttemptAsync(Guid quizId, string userId, int score, int maxScore, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var attempt = QuizAttempt.Create(quizId, userId, score, maxScore);
        db.QuizAttempts.Add(attempt);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<PlayerRanking>> GetTopPlayersAsync(int count, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        count = Math.Clamp(count, 1, 50);

        var grouped = await db.QuizAttempts
            .AsNoTracking()
            .GroupBy(a => a.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                TotalScore = g.Sum(a => a.Score),
                Attempts = g.Count()
            })
            .OrderByDescending(x => x.TotalScore)
            .Take(count)
            .ToListAsync(ct);

        return grouped
            .Select(x => new PlayerRanking(x.UserId, x.TotalScore, x.Attempts))
            .ToList();
    }

    public async Task<IReadOnlyList<QuizAttempt>> GetByUserAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.QuizAttempts
            .AsNoTracking()
            .Include(a => a.Quiz)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CompletedAt)
            .ToListAsync(ct);
    }
}