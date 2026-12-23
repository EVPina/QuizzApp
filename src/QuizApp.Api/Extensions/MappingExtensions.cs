using QuizApp.Api.DTOs.Favorites;
using QuizApp.Api.DTOs.Quizzes;
using QuizApp.Domain.Entities;

namespace QuizApp.Api.Extensions;

public static class MappingExtensions
{
    public static QuizListItemDto ToListItem(this Quiz q) =>
        new(q.Id, q.Title, q.Description, q.Category,
            q.AverageRating, q.RatingCount, q.CreatedAt);

    public static QuizDetailDto ToDetail(this Quiz q) =>
        new(q.Id, q.Title, q.Description, q.Category, q.CreatorId,
            q.AverageRating, q.RatingCount, q.CreatedAt,
            q.Questions
                .OrderBy(x => x.Order)
                .Select(x => new QuestionDto(
                    x.Id, x.Text, x.Order,
                    x.Options.Select(o => new QuestionOptionDto(o.Id, o.Text, o.IsCorrect)).ToList()))
                .ToList());

    public static FavoriteQuizDto ToFavorite(this Quiz q, DateTime addedAt) =>
        new(q.Id, q.Title, q.Category, q.AverageRating, q.RatingCount, addedAt);
}