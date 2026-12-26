using QuizApp.Domain.Entities;
using QuizApp.Infrastructure.Services;
using QuizApp.Tests.Helpers;
using Xunit;

namespace QuizApp.Tests.Services;

public class AttemptServiceTests
{
    [Fact]
    public async Task SaveAttemptAsync_PersistsScore()
    {
        var factory = new TestDbContextFactory();
        var quizService = new QuizService(factory);
        var attemptService = new AttemptService(factory);

        var quiz = await quizService.CreateAsync("T", "D", "C", "u1");
        await attemptService.SaveAttemptAsync(quiz.Id, "user1", 30, 50);

        var attempts = await attemptService.GetByUserAsync("user1");
        Assert.Single(attempts);
        Assert.Equal(30, attempts[0].Score);
    }

    [Fact]
    public async Task GetTopPlayersAsync_AggregatesByUser()
    {
        var factory = new TestDbContextFactory();
        var attemptService = new AttemptService(factory);

        Guid quizId;
        await using (var db = factory.CreateDbContext())
        {
            var quiz = Quiz.Create("T", "D", "C", "u1");
            db.Quizzes.Add(quiz);
            await db.SaveChangesAsync();
            quizId = quiz.Id;
        }

        await attemptService.SaveAttemptAsync(quizId, "user1", 20, 50);
        await attemptService.SaveAttemptAsync(quizId, "user1", 30, 50);
        await attemptService.SaveAttemptAsync(quizId, "user2", 40, 50);

        var top = await attemptService.GetTopPlayersAsync(10);

        Assert.Equal(2, top.Count);
        Assert.Equal("user1", top[0].Email); // 50
        Assert.Equal("user2", top[1].Email); // 40
    }
}