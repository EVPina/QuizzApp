using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuizApp.Infrastructure.Extensions;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// ── 1. Blazor ───────────────────────────────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

// ── 2. DbContexts ───────────────────────────────────────────
var cs = builder.Configuration.GetConnectionString("Default")
         ?? throw new InvalidOperationException("Falta ConnectionStrings:Default");

builder.Services.AddDbContextFactory<QuizDbContext>(o =>
    o.UseSqlServer(cs, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "quiz")));

builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlServer(cs, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));

// ── 3. Identity ─────────────────────────────────────────────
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

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.Cookie.Name = "QuizApp.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
    });

builder.Services.AddAuthorization();

// ── 4. Servicios de Infrastructure ──────────────────────────
builder.Services.AddInfrastructureServices();

var app = builder.Build();

// ── 5. Endpoints de auth (form-urlencoded) ──────────────────
app.MapPost("/api/auth/login", async (HttpContext ctx, SignInManager<ApplicationUser> signInManager) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var email = form["email"].ToString();
    var password = form["password"].ToString();

    var result = await signInManager.PasswordSignInAsync(email, password, false, false);
    return result.Succeeded ? Results.Redirect("/") : Results.Redirect("/login?error=1");
});

app.MapPost("/api/auth/register", async (HttpContext ctx, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var email = form["email"].ToString();
    var password = form["password"].ToString();
    var name = form["name"].ToString();

    var user = new ApplicationUser { UserName = email, Email = email, DisplayName = name };
    var result = await userManager.CreateAsync(user, password);
    if (!result.Succeeded)
    {
        var errors = string.Join("|", result.Errors.Select(e => e.Description));
        return Results.Redirect($"/register?error={Uri.EscapeDataString(errors)}");
    }

    await signInManager.SignInAsync(user, isPersistent: false);
    return Results.Redirect("/");
});

app.MapPost("/api/auth/logout", async (HttpContext ctx, SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
});

// ── 6. Pipeline ─────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();