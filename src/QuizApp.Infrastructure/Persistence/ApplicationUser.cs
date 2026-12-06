using Microsoft.AspNetCore.Identity;

namespace QuizApp.Infrastructure.Persistence;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}