using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi; 
using QuizApp.Api.Middleware;
using QuizApp.Infrastructure.Extensions;
using QuizApp.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ── 1. DbContexts (Una sola cadena, dos contextos) ──────────
var cs = builder.Configuration.GetConnectionString("Default")
         ?? throw new InvalidOperationException("Falta ConnectionStrings:Default");

builder.Services.AddDbContext<QuizDbContext>(o => 
    o.UseSqlServer(cs, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "quiz")));

builder.Services.AddDbContext<ApplicationDbContext>(o => 
    o.UseSqlServer(cs, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));


// ── 2. Identity (Configuración unificada) ───────────────────
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddSignInManager();


builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
}).AddCookie(IdentityConstants.ApplicationScheme, options => {
    options.Cookie.Name = "QuizApp.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();


// ── 3. Servicios de Infraestructura ─────────────────────────
builder.Services.AddInfrastructureServices();


// ── 4. Controladores y JSON ─────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
    });


// ── 5. CORS para Blazor ─────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        var origins = builder.Configuration
            .GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        policy.WithOrigins(origins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});


// ── 6. Swagger con XML + cookie auth ────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "QuizApp API",
        Version = "v1",
        Description = "API para gestión de quizzes, calificaciones y favoritos."
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);

    c.AddSecurityDefinition("cookieAuth", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Cookie,
        Name = "QuizApp.Auth",
        Description = "Autenticación por cookie de Identity."
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("cookieAuth", document)] = []
    });
});


// ── 7. Construcción de la App ───────────────────────────────
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "QuizApp API v1"));
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

// app.UseHttpsRedirection(); // Desactivado para evitar problemas con certificados en local
app.UseCors("BlazorClient");
app.UseAuthentication(); // 👈 Importante que esté antes de UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();