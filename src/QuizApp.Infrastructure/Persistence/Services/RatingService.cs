using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class RatingService : IRatingService
{
    private readonly QuizDbContext _db;

    public RatingService(QuizDbContext db) => _db = db;

    public async Task RateAsync(Guid quizId, string userId, int score, CancellationToken ct = default)
    {
        var quiz = await _db.Quizzes
            .Include(q => q.Ratings)
            .FirstOrDefaultAsync(q => q.Id == quizId, ct)
            ?? throw new DomainException("Quiz no encontrado.");

        var existing = quiz.Ratings.FirstOrDefault(r => r.UserId == userId);
        if (existing is null)
            quiz.Ratings.Add(QuizRating.Create(quizId, userId, score));
        else
            existing.UpdateScore(score);

        quiz.RecalculateRating(quiz.Ratings.Select(r => r.Score));

        await _db.SaveChangesAsync(ct);
    }

    public async Task<double?> GetUserRatingAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        var rating = await _db.QuizRatings
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.QuizId == quizId && r.UserId == userId, ct);
        return rating?.Score;
    }
}