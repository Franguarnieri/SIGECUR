using System.Text;
using System.Text.Json;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Sigecur.Api.Application;
using Sigecur.Api.Application.Common.DTOs;
using Sigecur.Api.Application.Common.Settings;
using Sigecur.Api.Infrastructure;
using Sigecur.Api.Infrastructure.Persistence;
using Sigecur.Api.Presentation.Filters;
using Sigecur.Api.Presentation.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ── Settings (strongly-typed) ────────────────────────────────
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.Section));
builder.Services.Configure<SecuritySettings>(builder.Configuration.GetSection(SecuritySettings.Section));

var jwtSettings = builder.Configuration.GetSection(JwtSettings.Section).Get<JwtSettings>()!;

// ── Controllers + Global Exception Filter ────────────────────
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.DefaultIgnoreCondition =
        System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

// ── FluentValidation ─────────────────────────────────────────
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Sobrescribe el comportamiento de error de validación con el formato estándar de la API
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ctx =>
    {
        var errors = ctx.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        var response = new ApiErrorResponse
        {
            Message = "Validation failed",
            ErrorCode = "VALIDATION_ERROR",
            Details = errors,
            Timestamp = DateTime.UtcNow.ToString("O"),
            Path = ctx.HttpContext.Request.Path.Value ?? string.Empty
        };

        return new BadRequestObjectResult(response);
    };
});

// ── Database (EF Core + PostgreSQL) ─────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
    );

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging().EnableDetailedErrors();
});

// ── Authentication (JWT Bearer) ──────────────────────────────
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.AccessSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };

        // Respuesta 401 en formato ApiErrorResponse
        options.Events = new JwtBearerEvents
        {
            OnChallenge = ctx =>
            {
                ctx.HandleResponse();
                ctx.Response.StatusCode = 401;
                ctx.Response.ContentType = "application/json";

                var error = new ApiErrorResponse
                {
                    Message = "Invalid or expired token",
                    ErrorCode = "UNAUTHORIZED",
                    Timestamp = DateTime.UtcNow.ToString("O"),
                    Path = ctx.Request.Path.Value ?? string.Empty
                };

                return ctx.Response.WriteAsync(JsonSerializer.Serialize(error,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            },
            OnForbidden = ctx =>
            {
                ctx.Response.StatusCode = 403;
                ctx.Response.ContentType = "application/json";

                var error = new ApiErrorResponse
                {
                    Message = "Insufficient permissions for this resource",
                    ErrorCode = "FORBIDDEN",
                    Timestamp = DateTime.UtcNow.ToString("O"),
                    Path = ctx.Request.Path.Value ?? string.Empty
                };

                return ctx.Response.WriteAsync(JsonSerializer.Serialize(error,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            }
        };
    });

// ── Authorization (autenticado por defecto en toda la API) ───
builder.Services.AddAuthorization(options =>
{
    // FallbackPolicy: todos los endpoints requieren auth salvo [AllowAnonymous]
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// ── CORS ─────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["*"];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedOrigins.Contains("*"))
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        else
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()
                  .WithExposedHeaders("X-Tenant-ID");
    });
});

// ── Swagger / OpenAPI ────────────────────────────────────────
if (builder.Configuration.GetValue<bool>("Swagger:Enabled", true))
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "SIGECUR API",
            Version = "v1",
            Description = "## Sistema de Gestión de Cursos\n\nBackend REST API\n\n" +
                          "**Autenticación:** Bearer Token (JWT)\n\n" +
                          "- `POST /api/v1/auth/login` → obtener access + refresh token\n" +
                          "- Incluir header: `Authorization: Bearer <accessToken>`"
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Access Token JWT. Obtenlo en /api/v1/auth/login"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                Array.Empty<string>()
            }
        });

        // Incluye comentarios XML si están disponibles
        var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath)) options.IncludeXmlComments(xmlPath);
    });
}

// ── Health Checks ────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!,
               name: "database", tags: ["db", "postgresql"]);

// ── Application + Infrastructure Services ───────────────────
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

// ════════════════════════════════════════════════════════════
var app = builder.Build();
// ════════════════════════════════════════════════════════════

// ── Middleware Pipeline ───────────────────────────────────────
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseCors();

if (app.Configuration.GetValue<bool>("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SIGECUR API v1");
        options.RoutePrefix = "api/docs";
        options.DocumentTitle = "SIGECUR API";
        options.DisplayRequestDuration();
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ── Database: migrar y sembrar al arrancar ───────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<Sigecur.Api.Application.Common.Interfaces.IPasswordHasher>();

    await DbSeeder.SeedAsync(db, passwordHasher);
}

// ── Start ────────────────────────────────────────────────────
var port = app.Configuration.GetValue<int>("ASPNETCORE_PORT", 8080);

app.Logger.LogInformation("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
app.Logger.LogInformation("  SIGECUR API (.NET 8)");
app.Logger.LogInformation("  Environment : {Env}", app.Environment.EnvironmentName);
app.Logger.LogInformation("  Swagger     : /api/docs");
app.Logger.LogInformation("  Health      : /api/v1/health");
app.Logger.LogInformation("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

await app.RunAsync();
