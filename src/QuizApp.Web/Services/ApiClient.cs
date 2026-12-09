using System.Net.Http.Json;
using QuizApp.Web.Models;

namespace QuizApp.Web.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http) => _http = http;

    // --- Quizzes ---
    public async Task<List<QuizListItemDto>> GetTopAsync(int count = 10) =>
        await _http.GetFromJsonAsync<List<QuizListItemDto>>($"/api/quizzes/top?count={count}") ?? new();

    public async Task<PagedResult<QuizListItemDto>?> SearchAsync(string? search, string? category, int page = 1) =>
        await _http.GetFromJsonAsync<PagedResult<QuizListItemDto>>($"/api/quizzes?search={search}&category={category}&page={page}");

    public async Task<QuizDetailDto?> GetByIdAsync(Guid id) =>
        await _http.GetFromJsonAsync<QuizDetailDto>($"/api/quizzes/{id}");

    // --- Ratings ---
    public async Task RateAsync(Guid quizId, int score)
    {
        var response = await _http.PostAsJsonAsync($"/api/quizzes/{quizId}/ratings", new { score });
        response.EnsureSuccessStatusCode();
    }

    public async Task<int?> GetMyRatingAsync(Guid quizId)
    {
        var response = await _http.GetAsync($"/api/quizzes/{quizId}/ratings/me");
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent) return null;
        var result = await response.Content.ReadFromJsonAsync<RatingResponse>();
        return result?.Score;
    }

    // --- Favorites ---
    public async Task ToggleFavoriteAsync(Guid quizId, bool isFavorite)
    {
        var method = isFavorite ? HttpMethod.Delete : HttpMethod.Post;
        var request = new HttpRequestMessage(method, $"/api/quizzes/{quizId}/favorite");
        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> IsFavoriteAsync(Guid quizId)
    {
        var result = await _http.GetFromJsonAsync<FavoriteStatus>($"/api/quizzes/{quizId}/favorite/status");
        return result?.IsFavorite ?? false;
    }

    public async Task<List<FavoriteQuizDto>> GetMyFavoritesAsync() =>
        await _http.GetFromJsonAsync<List<FavoriteQuizDto>>("/api/users/me/favorites") ?? new();

    // Clases internas para deserializar respuestas de la API
    private class RatingResponse { public int Score { get; set; } }
    private class FavoriteStatus { public bool IsFavorite { get; set; } }

    // Agrega estas clases al final del archivo o en Models
    public record RegisterRequest(string Email, string Password, string DisplayName);
    public record LoginRequest(string Email, string Password);

    // Agrega estos métodos a la clase ApiClient
    public async Task<HttpResponseMessage> RegisterAsync(RegisterRequest request)
    {
        return await _http.PostAsJsonAsync("/api/auth/register", request);
    }

    public async Task<HttpResponseMessage> LoginAsync(LoginRequest request)
    {
        return await _http.PostAsJsonAsync("/api/auth/login", request);
    }

    public async Task LogoutAsync()
    {
        await _http.PostAsync("/api/auth/logout", null);
    }
}