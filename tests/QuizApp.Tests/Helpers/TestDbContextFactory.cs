using Microsoft.EntityFrameworkCore;
using QuizApp.Infrastructure.Persistence;

namespace QuizApp.Tests.Helpers;

public class TestDbContextFactory : IDbContextFactory<QuizDbContext>
{
    private readonly DbContextOptions<QuizDbContext> _options;

    public TestDbContextFactory(string? databaseName = null)
    {
        _options = new DbContextOptionsBuilder<QuizDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;
    }

    public QuizDbContext CreateDbContext()
    {
        return new QuizDbContext(_options);
    }
}