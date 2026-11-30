using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.Entities;

public class QuestionOption
{
    public Guid Id { get; private set; }
    public Guid QuestionId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public bool IsCorrect { get; private set; }

    public Question Question { get; private set; } = null!;

    private QuestionOption() { }

    public static QuestionOption Create(Guid questionId, string text, bool isCorrect)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("El texto de la opción es obligatorio.");

        return new QuestionOption
        {
            Id = Guid.NewGuid(),
            QuestionId = questionId,
            Text = text.Trim(),
            IsCorrect = isCorrect
        };
    }
}