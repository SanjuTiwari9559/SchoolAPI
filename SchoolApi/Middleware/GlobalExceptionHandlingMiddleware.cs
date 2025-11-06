using SchoolApi.Infrastructure.Interfaces;
using SchoolApi.Models.Entities;
using System.Net;
using System.Text.Json;

namespace SchoolApi.Middleware
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IUnitOfWork uow)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, uow);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, IUnitOfWork uow)
        {
            // Log to Console / File
            _logger.LogError(ex, "Unhandled exception at {Path}", context.Request.Path);

            // Save to Database
            try
            {
                var repo = uow.Repository<LogEntry>();
                await repo.AddAsync(new LogEntry
                {
                    Level = "Error",
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    Source = ex.Source,
                    RequestPath = context.Request.Path,
                    User = context.User?.Identity?.Name,
                    Timestamp = DateTime.UtcNow
                });
                await uow.SaveAsync();
            }
            catch (Exception dbEx)
            {
                _logger.LogError(dbEx, "⚠️ Failed to write to LogEntry table");
            }

            // Return uniform JSON response
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new
            {
                success = false,
                message = "An unexpected error occurred. Please try again later.",
                errorId = Guid.NewGuid().ToString() // optional correlation id
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}

