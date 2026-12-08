using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuizApp.Infrastructure.Persistence;

public class QuizDbContextFactory : IDesignTimeDbContextFactory<QuizDbContext>
{
    public QuizDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("QUIZAPP_CONNECTION")
            ?? "Server=.\\SQLEXPRESS;Database=QuizApp;Trusted_Connection=True;TrustServerCertificate=True;";
        
        var options = new DbContextOptionsBuilder<QuizDbContext>()
            .UseSqlServer(cs, sql => 
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "quiz"))
            .Options;
            
        return new QuizDbContext(options);
    }
}

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("QUIZAPP_CONNECTION")
            ?? "Server=.\\SQLEXPRESS;Database=QuizApp;Trusted_Connection=True;TrustServerCertificate=True;";
        
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(cs, sql => 
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "identity"))
            .Options;
            
        return new ApplicationDbContext(options);
    }
}