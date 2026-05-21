using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Setis.Users.Application.Common;
using Setis.Users.Domain.Exceptions;

namespace Setis.Users.Api.Middleware;

/// <summary>
/// Middleware global para tratamento padronizado de exceções.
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = MapException(exception);

        if (statusCode == (int)HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception occurred.");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = ApiResponse<object>.Fail(message);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private static (int StatusCode, string Message) MapException(Exception exception) =>
        exception switch
        {
            NotFoundException notFound => ((int)HttpStatusCode.NotFound, notFound.Message),
            ConflictException conflict => ((int)HttpStatusCode.Conflict, conflict.Message),
            Domain.Exceptions.ValidationException validation => ((int)HttpStatusCode.BadRequest, validation.Message),
            FluentValidation.ValidationException fluentValidation => ((int)HttpStatusCode.BadRequest, fluentValidation.Message),
            DbUpdateException dbUpdate when IsUniqueConstraintViolation(dbUpdate) =>
                ((int)HttpStatusCode.Conflict, "Email is already registered."),
            _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true
        || exception.InnerException?.Message.Contains("unique", StringComparison.OrdinalIgnoreCase) == true;
}
