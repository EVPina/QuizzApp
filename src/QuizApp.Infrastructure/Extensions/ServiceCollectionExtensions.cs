using Microsoft.Extensions.DependencyInjection;
using QuizApp.Infrastructure.Services;
using QuizApp.Infrastructure.Services.Interfaces;

namespace QuizApp.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IAttemptService, AttemptService>();
        return services;
    }
}