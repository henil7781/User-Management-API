using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ─── Register Services ────────────────────────────────────────────────────────
builder.Services.AddControllers();          // MVC Controllers with model validation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title       = "User Management API",
        Version     = "v1",
        Description = "A RESTful API for managing users with custom middleware for logging and simulated authentication."
    });

    // Tell Swagger about the required API key header
    options.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In          = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name        = "X-Api-Key",
        Type        = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Description = "Enter your API key. Default: my-secret-api-key"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id   = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ─── Middleware Pipeline (Order matters!) ─────────────────────────────────────

// 1. Logging Middleware – always first so every request is captured
app.UseRequestLogging();

// 2. Swagger UI (available in all environments for demo/testing purposes)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
    c.RoutePrefix = "swagger";
});

// 3. API Key Authentication Middleware – Swagger routes are excluded inside the middleware
app.UseApiKeyAuth();

app.UseHttpsRedirection();

// 4. Route to Controllers
app.MapControllers();

app.Run();
