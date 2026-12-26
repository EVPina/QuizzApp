using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class RatingService : IRatingService
{
    private readonly IDbContextFactory<QuizDbContext> _dbFactory;

    public RatingService(IDbContextFactory<QuizDbContext> dbFactory) => _dbFactory = dbFactory;

   public async Task RateAsync(Guid quizId, string userId, int score, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var quiz = await db.Quizzes.Include(q => q.Ratings)
            .FirstOrDefaultAsync(q => q.Id == quizId, ct)
            ?? throw new DomainException("Quiz no encontrado.");

        var existing = quiz.Ratings.FirstOrDefault(r => r.UserId == userId);
        if (existing is null)
        {
            var newRating = QuizRating.Create(quizId, userId, score);
            db.QuizRatings.Add(newRating); // 👈 solo agregar aquí
            // NO hacer quiz.Ratings.Add(newRating) porque EF Core ya lo rastrea por la relación
        }
        else
        {
            existing.UpdateScore(score);
        }

        // Para recalcular, necesitamos incluir la nueva calificación en la colección en memoria
        // Si no la agregamos a quiz.Ratings, el cálculo no la incluye.
        // Opción: recalcular manualmente después de guardar
        await db.SaveChangesAsync(ct);

        // Recargar el quiz con las calificaciones actualizadas para recalcular
        var updatedQuiz = await db.Quizzes.Include(q => q.Ratings)
            .FirstAsync(q => q.Id == quizId, ct);
        updatedQuiz.RecalculateRating(updatedQuiz.Ratings.Select(r => r.Score));
        await db.SaveChangesAsync(ct);
    }
    public async Task<double?> GetUserRatingAsync(Guid quizId, string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var rating = await db.QuizRatings.AsNoTracking()
            .FirstOrDefaultAsync(r => r.QuizId == quizId && r.UserId == userId, ct);
        return rating?.Score;
    }
}