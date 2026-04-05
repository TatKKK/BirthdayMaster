using System.Net;
using System.Text.Json;
using BirthdayMaster.API.Models;
using BirthdayMaster.API.Serialization;
using BirthdayMaster.Application.Common;
using FluentValidation;

namespace BirthdayMaster.API.Middleware;

/// <summary>
/// Maps application and unexpected exceptions to <see cref="ApiErrorResponse"/> (same shape as model validation errors).
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, body) = MapException(exception);
        if (status == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, ApiJson.Options));
    }

    private static (HttpStatusCode Status, ApiErrorResponse Body) MapException(Exception exception)
    {
        return exception switch
        {
            NotFoundException nf => (
                HttpStatusCode.NotFound,
                new ApiErrorResponse { Error = "NotFound", Message = nf.Message, Details = null }),
            BadRequestAppException br => (
                HttpStatusCode.BadRequest,
                new ApiErrorResponse { Error = "BadRequest", Message = br.Message, Details = null }),
            ValidationException ve => (
                HttpStatusCode.BadRequest,
                new ApiErrorResponse
                {
                    Error = "ValidationError",
                    Message = "One or more validation errors occurred.",
                    Details = ErrorDetailNormalizer.Normalize(
                        ve.Errors
                            .GroupBy(e => string.IsNullOrEmpty(e.PropertyName) ? "_" : e.PropertyName)
                            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
                }),
            _ => (
                HttpStatusCode.InternalServerError,
                new ApiErrorResponse
                {
                    Error = "ServerError",
                    Message = "An unexpected error occurred.",
                    Details = null
                })
        };
    }
}
