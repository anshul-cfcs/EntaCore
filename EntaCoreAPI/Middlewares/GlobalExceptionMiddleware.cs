using Domain.Enums;
using Domain.Exceptions;

namespace EntaCoreAPI.Middlewares
{
    public sealed class GlobalExceptionMiddleware(
        RequestDelegate next,
        IWebHostEnvironment environment,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                var error = ex as AppException;
                var status = error?.StatusCode ?? StatusCodes.Status500InternalServerError;
                var traceId = context.TraceIdentifier;
                if (status >= 500 || ex.InnerException is not null)
                {
                    logger.Log(status >= 500 ? LogLevel.Error : LogLevel.Warning, ex,
                        "Request {Method} {Path} failed with {StatusCode}. Reference {TraceId}",
                        context.Request.Method, context.Request.Path, status, traceId);
                }

                // TokenValidationMiddleware sets RoleID only after validating the current session.
                var showDetails = environment.IsDevelopment() ||
                    (environment.IsProduction() &&
                     context.User.Identity?.IsAuthenticated == true &&
                     int.TryParse(context.Items["RoleID"] as string, out var roleId) &&
                     (LoginType)roleId is LoginType.SuperAdmin or LoginType.TenantAdmin);
                var message = showDetails ? ex.GetBaseException().Message : error?.Message;
                if (string.IsNullOrWhiteSpace(message))
                    message = $"An unexpected error occurred. Reference: {traceId}";

                context.Response.Clear();
                context.Response.StatusCode = status;
                context.Response.Headers.CacheControl = "no-store";
                await context.Response.WriteAsJsonAsync(new { message, traceId }, context.RequestAborted);
            }
        }
    }
}
