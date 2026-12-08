using System.Net;
using System.Text.Json;
using QuizApp.Api.DTOs.Common;
using QuizApp.Domain.Exceptions;

namespace QuizApp.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            await WriteError(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteError(context, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await WriteError(context, HttpStatusCode.InternalServerError,
                "Ocurrió un error inesperado.");
        }
    }

    private static async Task WriteError(HttpContext ctx, HttpStatusCode status, string message)
    {
        ctx.Response.ContentType = "application/json";
        ctx.Response.StatusCode = (int)status;
        var payload = JsonSerializer.Serialize(new ErrorResponse(message),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await ctx.Response.WriteAsync(payload);
    }
}