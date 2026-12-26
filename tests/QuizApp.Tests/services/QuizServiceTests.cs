using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Infrastructure.Services;
using QuizApp.Tests.Helpers;
using Xunit;

namespace QuizApp.Tests.Services;

public class QuizServiceTests
{
    private static QuizService CreateService(TestDbContextFactory factory) => new QuizService(factory);

    [Fact]
    public async Task CreateFullQuizAsync_WithValidData_CreatesQuizWithQuestionsAndOptions()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory);

        var questions = new List<(string Text, List<(string Text, bool IsCorrect)> Options)>
        {
            ("¿Capital de Francia?", new List<(string, bool)> { ("París", true), ("Madrid", false) }),
            ("¿Capital de Japón?", new List<(string, bool)> { ("Tokio", true), ("Seúl", false) })
        };

        var quiz = await service.CreateFullQuizAsync("Capitales", "Desc", "Geografía", "user1", questions);

        Assert.NotNull(quiz);
        Assert.Equal("Capitales", quiz.Title);
        Assert.Equal(2, quiz.Questions.Count);
        Assert.All(quiz.Questions, q => Assert.Equal(2, q.Options.Count));
        Assert.All(quiz.Questions, q => Assert.Single(q.Options, o => o.IsCorrect));
    }

    [Fact]
    public async Task GetTopAsync_ReturnsOrderedByAverageRatingThenCount()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory);

        await using (var db = factory.CreateDbContext())
        {
            var q1 = Quiz.Create("Quiz A", "d", "c", "u1");
            q1.RecalculateRating(new[] { 5, 5 }); // avg 5, count 2
            var q2 = Quiz.Create("Quiz B", "d", "c", "u1");
            q2.RecalculateRating(new[] { 5 }); // avg 5, count 1
            var q3 = Quiz.Create("Quiz C", "d", "c", "u1");
            q3.RecalculateRating(new[] { 4, 4 }); // avg 4, count 2
            db.Quizzes.AddRange(q1, q2, q3);
            await db.SaveChangesAsync();
        }

        var top = await service.GetTopAsync(2);

        Assert.Equal(2, top.Count);
        Assert.Equal("Quiz A", top[0].Title); // avg 5, count 2
        Assert.Equal("Quiz B", top[1].Title); // avg 5, count 1
    }

    [Fact]
    public async Task UpdateAsync_WithDifferentUser_ThrowsDomainException()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory);

        var quiz = await service.CreateAsync("T", "D", "C", "owner");
        await Assert.ThrowsAsync<DomainException>(() =>
            service.UpdateAsync(quiz.Id, "New", "D", "C", "other-user"));
    }

    [Fact]
    public async Task DeleteAsync_WithOwner_RemovesQuiz()
    {
        var factory = new TestDbContextFactory();
        var service = CreateService(factory);

        var quiz = await service.CreateAsync("T", "D", "C", "owner");
        await service.DeleteAsync(quiz.Id, "owner");

        await using var db = factory.CreateDbContext();
        Assert.Null(await db.Quizzes.FindAsync(quiz.Id));
    }
}