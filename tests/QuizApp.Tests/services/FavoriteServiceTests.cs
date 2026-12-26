using QuizApp.Infrastructure.Services;
using QuizApp.Tests.Helpers;
using Xunit;

namespace QuizApp.Tests.Services;

public class FavoriteServiceTests
{
    [Fact]
    public async Task AddAsync_IsIdempotent()
    {
        var factory = new TestDbContextFactory();
        var quizService = new QuizService(factory);
        var favService = new FavoriteService(factory);

        var quiz = await quizService.CreateAsync("T", "D", "C", "u1");
        await favService.AddAsync(quiz.Id, "user1");
        await favService.AddAsync(quiz.Id, "user1");

        var list = await favService.ListAsync("user1");
        Assert.Single(list);
    }

    [Fact]
    public async Task RemoveAsync_RemovesFavorite()
    {
        var factory = new TestDbContextFactory();
        var quizService = new QuizService(factory);
        var favService = new FavoriteService(factory);

        var quiz = await quizService.CreateAsync("T", "D", "C", "u1");
        await favService.AddAsync(quiz.Id, "user1");
        await favService.RemoveAsync(quiz.Id, "user1");

        var list = await favService.ListAsync("user1");
        Assert.Empty(list);
    }
}