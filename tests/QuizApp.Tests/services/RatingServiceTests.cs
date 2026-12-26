using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Infrastructure.Services;
using QuizApp.Tests.Helpers;
using Xunit;

namespace QuizApp.Tests.Services;

public class RatingServiceTests
{
    [Fact]
    public async Task RateAsync_FirstTime_AddsRatingAndUpdatesAverage()
    {
        // Cada test debe tener su propia base en memoria con nombre único
        var factory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var ratingService = new RatingService(factory);

        Guid quizId;
        await using (var db = factory.CreateDbContext())
        {
            var quiz = Quiz.Create("T", "D", "C", "u1");
            db.Quizzes.Add(quiz);
            await db.SaveChangesAsync();
            quizId = quiz.Id;
        }

        await ratingService.RateAsync(quizId, "user1", 5);

        await using var dbCheck = factory.CreateDbContext();
        var updated = await dbCheck.Quizzes.Include(q => q.Ratings).FirstOrDefaultAsync(q => q.Id == quizId);
        Assert.Equal(5m, updated!.AverageRating);
        Assert.Equal(1, updated.RatingCount);
        Assert.Single(updated.Ratings);
    }
    
    [Fact]
    public async Task RateAsync_SecondTime_UpdatesExistingRatingWithoutDuplicating()
    {
        var factory = new TestDbContextFactory();
        var ratingService = new RatingService(factory);

        Guid quizId;
        await using (var db = factory.CreateDbContext())
        {
            var quiz = Quiz.Create("T", "D", "C", "u1");
            db.Quizzes.Add(quiz);
            await db.SaveChangesAsync();
            quizId = quiz.Id;
        }

        await ratingService.RateAsync(quizId, "user1", 5);
        await ratingService.RateAsync(quizId, "user1", 3);

        await using var dbCheck = factory.CreateDbContext();
        var updated = await dbCheck.Quizzes.FindAsync(quizId);
        Assert.Equal(3m, updated!.AverageRating);
        Assert.Equal(1, updated.RatingCount);
    }

    [Fact]
    public async Task RateAsync_WithInvalidScore_ThrowsDomainException()
    {
        var factory = new TestDbContextFactory();
        var ratingService = new RatingService(factory);

        Guid quizId;
        await using (var db = factory.CreateDbContext())
        {
            var quiz = Quiz.Create("T", "D", "C", "u1");
            db.Quizzes.Add(quiz);
            await db.SaveChangesAsync();
            quizId = quiz.Id;
        }

        await Assert.ThrowsAsync<DomainException>(() =>
            ratingService.RateAsync(quizId, "user1", 10));
    }
}