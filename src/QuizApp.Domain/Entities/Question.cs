using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.Entities;

public class Question
{
    public Guid Id { get; private set; }
    public Guid QuizId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public int Order { get; private set; }

    public Quiz Quiz { get; private set; } = null!;
    public ICollection<QuestionOption> Options { get; private set; } = new List<QuestionOption>();

    private Question() { }

    public static Question Create(Guid quizId, string text, int order)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("El texto de la pregunta es obligatorio.");

        return new Question
        {
            Id = Guid.NewGuid(),
            QuizId = quizId,
            Text = text.Trim(),
            Order = order
        };
    }
}