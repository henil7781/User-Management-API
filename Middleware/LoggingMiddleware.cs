namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Custom middleware that logs every incoming HTTP request's method and path to the console.
    /// </summary>
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var method = context.Request.Method;
            var path   = context.Request.Path;
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _logger.LogInformation("[{Timestamp}] Incoming Request: {Method} {Path}", timestamp, method, path);
            Console.WriteLine($"[{timestamp}] {method} {path}");

            await _next(context);

            _logger.LogInformation("[{Timestamp}] Response Status: {StatusCode}", timestamp, context.Response.StatusCode);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class LoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
            => builder.UseMiddleware<LoggingMiddleware>();
    }
}
