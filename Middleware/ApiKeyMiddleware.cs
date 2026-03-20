namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Simulated authentication middleware.
    /// Checks for the presence of an 'X-Api-Key' header on every request.
    /// Returns 401 Unauthorized if the header is missing or invalid.
    /// </summary>
    public class ApiKeyMiddleware
    {
        private const string ApiKeyHeaderName = "X-Api-Key";

        // In a real app this would come from configuration / a secret store.
        private const string ValidApiKey = "my-secret-api-key";

        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyMiddleware> _logger;

        public ApiKeyMiddleware(RequestDelegate next, ILogger<ApiKeyMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Allow Swagger UI to pass through without an API key
            var path = context.Request.Path.ToString();
            if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                _logger.LogWarning("API key missing for {Path}", path);
                context.Response.StatusCode  = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(
                    "{\"error\": \"Unauthorized - Missing X-Api-Key header.\"}");
                return;
            }

            if (!ValidApiKey.Equals(extractedApiKey, StringComparison.Ordinal))
            {
                _logger.LogWarning("Invalid API key provided for {Path}", path);
                context.Response.StatusCode  = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(
                    "{\"error\": \"Unauthorized - Invalid API Key.\"}");
                return;
            }

            await _next(context);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class ApiKeyMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuth(this IApplicationBuilder builder)
            => builder.UseMiddleware<ApiKeyMiddleware>();
    }
}
