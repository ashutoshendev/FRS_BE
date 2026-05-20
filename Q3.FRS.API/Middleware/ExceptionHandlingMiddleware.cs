using System.Net;
using System.Text.Json;
using Q3.FRS.UTILITY.Helper;
using Q3.FRS.UTILITY.Helper.Common;
using FluentValidation;

namespace Q3.FRS.API.Middleware;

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
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception occurred while processing request.");
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, response) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                ApiResponse<object>.Fail("Validation failed.", validationException.Errors.Select(x => x.ErrorMessage).ToList())),
            NotFoundException notFoundException => (
                HttpStatusCode.NotFound,
                ApiResponse<object>.Fail(notFoundException.Message)),
            ConflictException conflictException => (
                HttpStatusCode.Conflict,
                ApiResponse<object>.Fail(conflictException.Message)),
            UnauthorizedAppException unauthorizedAppException => (
                HttpStatusCode.Unauthorized,
                ApiResponse<object>.Fail(unauthorizedAppException.Message)),
            _ => (
                HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail("An unexpected server error occurred."))
        };

        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
