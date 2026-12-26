using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class QuizService : IQuizService
{
    private readonly IDbContextFactory<QuizDbContext> _dbFactory;

    public QuizService(IDbContextFactory<QuizDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<Quiz?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Quizzes
            .Include(q => q.Questions).ThenInclude(x => x.Options)
            .FirstOrDefaultAsync(q => q.Id == id, ct);
    }

    public async Task<(IReadOnlyList<Quiz> Items, int Total)> SearchAsync(
        string? search, string? category, int page, int pageSize, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var query = db.Quizzes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(q => q.Title.Contains(search) || q.Description.Contains(search));
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(q => q.Category == category);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(q => q.AverageRating)
            .ThenByDescending(q => q.RatingCount)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<IReadOnlyList<Quiz>> GetTopAsync(int count, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        count = Math.Clamp(count, 1, 50);
        return await db.Quizzes.AsNoTracking()
            .OrderByDescending(q => q.AverageRating)
            .ThenByDescending(q => q.RatingCount)
            .Take(count).ToListAsync(ct);
    }

    public async Task<Quiz> CreateAsync(string title, string description, string category,
        string creatorId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var quiz = Quiz.Create(title, description, category, creatorId);
        db.Quizzes.Add(quiz);
        await db.SaveChangesAsync(ct);
        return quiz;
    }

    public async Task UpdateAsync(Guid id, string title, string description, string category,
        string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var quiz = await db.Quizzes.FirstOrDefaultAsync(q => q.Id == id, ct)
                   ?? throw new DomainException("Quiz no encontrado.");
        if (!quiz.IsOwnedBy(userId))
            throw new DomainException("No tienes permiso para editar este quiz.");
        quiz.Update(title, description, category);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var quiz = await db.Quizzes.FirstOrDefaultAsync(q => q.Id == id, ct)
                   ?? throw new DomainException("Quiz no encontrado.");
        if (!quiz.IsOwnedBy(userId))
            throw new DomainException("No tienes permiso para eliminar este quiz.");
        db.Quizzes.Remove(quiz);
        await db.SaveChangesAsync(ct);
    }

    public async Task<Quiz> CreateFullQuizAsync(string title, string description, string category, string creatorId,
        List<(string Text, List<(string Text, bool IsCorrect)> Options)> questions, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var quiz = Quiz.Create(title, description, category, creatorId);

        int order = 1;
        foreach (var q in questions)
        {
            var question = Question.Create(quiz.Id, q.Text, order++);

            foreach (var opt in q.Options)
            {
                question.Options.Add(QuestionOption.Create(question.Id, opt.Text, opt.IsCorrect));
            }

            quiz.Questions.Add(question);
        }

        db.Quizzes.Add(quiz);
        await db.SaveChangesAsync(ct);
        return quiz;
    }

    public async Task<IReadOnlyList<Quiz>> GetByCreatorAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Quizzes
            .AsNoTracking()
            .Where(q => q.CreatorId == userId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync(ct);
    }

   public async Task UpdateFullQuizAsync(Guid id, string title, string description, string category, string userId,
    List<(string Text, List<(string Text, bool IsCorrect)> Options)> questions, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var quiz = await db.Quizzes
            .Include(q => q.Questions).ThenInclude(x => x.Options)
            .FirstOrDefaultAsync(q => q.Id == id, ct)
            ?? throw new DomainException("Quiz no encontrado.");

        if (!quiz.IsOwnedBy(userId))
            throw new DomainException("No tienes permiso para editar este quiz.");

        // 1. Actualizar datos básicos
        quiz.Update(title, description, category);
        await db.SaveChangesAsync(ct);

        // 2. Eliminar preguntas y opciones existentes (carga en memoria, pero ya las tenemos)
        if (quiz.Questions.Any())
        {
            db.QuestionOptions.RemoveRange(quiz.Questions.SelectMany(q => q.Options));
            db.Questions.RemoveRange(quiz.Questions);
            await db.SaveChangesAsync(ct);
        }

        // 3. Recargar el quiz para que no tenga preguntas rastreadas
        db.ChangeTracker.Clear();
        var updatedQuiz = await db.Quizzes.FirstAsync(q => q.Id == id, ct);

        // 4. Crear nuevas preguntas y opciones
        int order = 1;
        foreach (var q in questions)
        {
            var question = Question.Create(updatedQuiz.Id, q.Text, order++);
            foreach (var opt in q.Options)
            {
                question.Options.Add(QuestionOption.Create(question.Id, opt.Text, opt.IsCorrect));
            }
            db.Questions.Add(question);
        }

        await db.SaveChangesAsync(ct);
    }
}