using LibraryManagement.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure;

/// <summary>Turns errors into safe responses. Internal details are logged, never returned.</summary>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
    {
        var (status, message) = ex switch
        {
            BadHttpRequestException bad => (bad.StatusCode, "The request is invalid."),
            NotFoundException => (404, ex.Message),
            BusinessRuleException => (409, ex.Message),
            DbUpdateConcurrencyException => (409, "The record changed. Reload and try again."),
            DbUpdateException => (409, "The change conflicts with existing data (duplicate or record in use)."),
            _ => (500, "An unexpected error occurred.")
        };
        if (ex is not (NotFoundException or BusinessRuleException)) logger.LogError(ex, "Request failed");

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = message }, ct);
        return true;
    }
}
