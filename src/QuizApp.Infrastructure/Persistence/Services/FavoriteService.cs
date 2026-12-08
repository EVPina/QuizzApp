using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class FavoriteService : IFavoriteService
{
    private readonly QuizDbContext _db;
    public FavoriteService(QuizDbContext db) => _db = db;

    public async Task AddAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        var exists = await _db.UserFavorites
            .AnyAsync(f => f.QuizId == quizId && f.UserId == userId, ct);
        if (exists) return;
        _db.UserFavorites.Add(UserFavorite.Create(quizId, userId));
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        var fav = await _db.UserFavorites
            .FirstOrDefaultAsync(f => f.QuizId == quizId && f.UserId == userId, ct);
        if (fav is null) return;
        _db.UserFavorites.Remove(fav);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Quiz>> ListAsync(string userId, CancellationToken ct = default)
    {
        return await _db.UserFavorites.AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.Quiz).ToListAsync(ct);
    }

    public Task<bool> IsFavoriteAsync(Guid quizId, string userId, CancellationToken ct = default) =>
        _db.UserFavorites.AnyAsync(f => f.QuizId == quizId && f.UserId == userId, ct);

    public async Task<IReadOnlyList<(Quiz Quiz, DateTime AddedAt)>> ListWithDatesAsync(
        string userId, CancellationToken ct = default)
    {
        return await _db.UserFavorites.AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new ValueTuple<Quiz, DateTime>(f.Quiz, f.CreatedAt))
            .ToListAsync(ct);
    }
}