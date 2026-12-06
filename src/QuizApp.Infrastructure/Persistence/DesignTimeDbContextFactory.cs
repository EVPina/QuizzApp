using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuizApp.Infrastructure.Persistence;

public class QuizDbContextFactory : IDesignTimeDbContextFactory<QuizDbContext>
{
    public QuizDbContext CreateDbContext(string[] args)
    {
         var connectionString = Environment.GetEnvironmentVariable("QUIZAPP_QUIZ_CONNECTION")
            ?? "Server=LAPTOP-B2644DGU\\SQLEXPRESS;Database=QuizApp_Quiz;User Id=sa;Password=123456;Trusted_Connection=True;TrustServerCertificate=True;";
            
        var options = new DbContextOptionsBuilder<QuizDbContext>()
            .UseSqlServer(connectionString)
            .Options;
        return new QuizDbContext(options);
    }
}

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("QUIZAPP_IDENTITY_CONNECTION")
            ?? "Server=LAPTOP-B2644DGU\\SQLEXPRESS;Database=QuizApp_Identity;User Id=sa;Password=123456;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;
        return new ApplicationDbContext(options);
    }
}