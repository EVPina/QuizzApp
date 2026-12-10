using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Services;

public class QuizService : IQuizService
{
    private readonly QuizDbContext _db;
    public QuizService(QuizDbContext db) => _db = db;

    public Task<Quiz?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Quizzes
           .Include(q => q.Questions).ThenInclude(x => x.Options)
           .FirstOrDefaultAsync(q => q.Id == id, ct);

    public async Task<(IReadOnlyList<Quiz> Items, int Total)> SearchAsync(
        string? search, string? category, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var query = _db.Quizzes.AsNoTracking();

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
        count = Math.Clamp(count, 1, 50);
        return await _db.Quizzes.AsNoTracking()
            .OrderByDescending(q => q.AverageRating)
            .ThenByDescending(q => q.RatingCount)
            .Take(count).ToListAsync(ct);
    }

    public async Task<Quiz> CreateAsync(string title, string description, string category,
        string creatorId, CancellationToken ct = default)
    {
        var quiz = Quiz.Create(title, description, category, creatorId);
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync(ct);
        return quiz;
    }

    public async Task UpdateAsync(Guid id, string title, string description, string category,
        string userId, CancellationToken ct = default)
    {
        var quiz = await _db.Quizzes.FirstOrDefaultAsync(q => q.Id == id, ct)
                   ?? throw new DomainException("Quiz no encontrado.");
        if (!quiz.IsOwnedBy(userId))
            throw new DomainException("No tienes permiso para editar este quiz.");
        quiz.Update(title, description, category);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var quiz = await _db.Quizzes.FirstOrDefaultAsync(q => q.Id == id, ct)
                   ?? throw new DomainException("Quiz no encontrado.");
        if (!quiz.IsOwnedBy(userId))
            throw new DomainException("No tienes permiso para eliminar este quiz.");
        _db.Quizzes.Remove(quiz);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<Quiz> CreateFullQuizAsync(string title, string description, string category, string creatorId, 
    List<(string Text, List<(string Text, bool IsCorrect)> Options)> questions, CancellationToken ct = default)
    {
        // 1. Creamos la entidad principal
        var quiz = Quiz.Create(title, description, category, creatorId);
        
        // 2. Creamos las preguntas y opciones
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

        // 3. Guardamos todo de golpe (EF Core se encarga de las relaciones)
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync(ct);
        
        return quiz;
    }
}