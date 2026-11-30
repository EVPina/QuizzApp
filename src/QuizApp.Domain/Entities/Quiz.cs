using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.Entities;

public class Quiz
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string CreatorId { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    // Campos agregados para el ranking — se actualizan al calificar
    public decimal AverageRating { get; private set; }
    public int RatingCount { get; private set; }

    public ICollection<Question> Questions { get; private set; } = new List<Question>();
    public ICollection<QuizRating> Ratings { get; private set; } = new List<QuizRating>();

    private Quiz() { } // Para EF Core

    public static Quiz Create(string title, string description, string category, string creatorId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("El título es obligatorio.");
        if (title.Length > 150)
            throw new DomainException("El título no puede superar los 150 caracteres.");
        if (string.IsNullOrWhiteSpace(category))
            throw new DomainException("La categoría es obligatoria.");

        return new Quiz
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Category = category.Trim(),
            CreatorId = creatorId,
            CreatedAt = DateTime.UtcNow,
            AverageRating = 0,
            RatingCount = 0
        };
    }

    public void Update(string title, string description, string category)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("El título es obligatorio.");

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Category = category.Trim();
    }

    /// <summary>
    /// Recalcula el promedio y la cantidad de calificaciones.
    /// Se llama después de agregar o quitar una calificación.
    /// </summary>
    public void RecalculateRating(IEnumerable<int> scores)
    {
        var list = scores.ToList();
        RatingCount = list.Count;
        AverageRating = list.Count == 0 ? 0 : Math.Round((decimal)list.Average(), 2);
    }

    public bool IsOwnedBy(string userId) => CreatorId == userId;
}