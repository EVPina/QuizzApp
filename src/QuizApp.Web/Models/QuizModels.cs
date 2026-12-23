// QuizApp.Web/Models/QuizModels.cs
namespace QuizApp.Web.Models;

public record QuizListItemDto(Guid Id, string Title, string Description, string Category, decimal AverageRating, int RatingCount, DateTime CreatedAt);
public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize);
public record QuizDetailDto(Guid Id, string Title, string Description, string Category, string CreatorId, decimal AverageRating, int RatingCount, DateTime CreatedAt, List<QuestionDto> Questions);
public record QuestionDto(Guid Id, string Text, int Order, List<QuestionOptionDto> Options);
public record QuestionOptionDto(Guid Id, string Text);
public record FavoriteQuizDto(Guid Id, string Title, string Category, decimal AverageRating, int RatingCount, DateTime AddedAt);
public record CreateQuizRequest(string Title, string Description, string Category, List<CreateQuestionRequest> Questions);
public record CreateQuestionRequest(string Text, List<CreateOptionRequest> Options);
public record CreateOptionRequest(string Text, bool IsCorrect);