using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class FavoriteService : IFavoriteService
{
    private readonly IDbContextFactory<QuizDbContext> _dbFactory;

    public FavoriteService(IDbContextFactory<QuizDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task AddAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var exists = await db.UserFavorites
            .AnyAsync(f => f.QuizId == quizId && f.UserId == userId, ct);
        if (exists) return;
        db.UserFavorites.Add(UserFavorite.Create(quizId, userId));
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var fav = await db.UserFavorites
            .FirstOrDefaultAsync(f => f.QuizId == quizId && f.UserId == userId, ct);
        if (fav is null) return;
        db.UserFavorites.Remove(fav);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Quiz>> ListAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.UserFavorites.AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.Quiz).ToListAsync(ct);
    }

    public Task<bool> IsFavoriteAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        return _dbFactory.CreateDbContextAsync(ct)
            .ContinueWith(t => t.Result.UserFavorites
                .AnyAsync(f => f.QuizId == quizId && f.UserId == userId, ct)).Unwrap();
    }

    public async Task<IReadOnlyList<(Quiz Quiz, DateTime AddedAt)>> ListWithDatesAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.UserFavorites.AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new ValueTuple<Quiz, DateTime>(f.Quiz, f.CreatedAt))
            .ToListAsync(ct);
    }
}