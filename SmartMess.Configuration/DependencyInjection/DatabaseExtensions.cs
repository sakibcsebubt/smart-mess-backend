using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SmartMess.Configuration.DependencyInjection;

public static class DatabaseExtensions
{
    public static async Task ApplySqlMigrationsAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        await SqlMigrationRunner.RunAsync(scope.ServiceProvider.GetRequiredService<SmartMessDbContext>(), app.Logger);
    }

    /// <summary>Creates the owner account from the configuration if there is none.</summary>
    public static async Task EnsureOwnerAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        if (await unitOfWork.Users.OwnerExistsAsync()) return;

        var password = app.Configuration["Owner:Password"];
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            app.Logger.LogWarning("There is no owner account. Set Owner:Username and Owner:Password (at least 8 characters) and restart.");
            return;
        }
        var owner = new User
        {
            Username = UserAccount.Normalize(app.Configuration["Owner:Username"] ?? "owner"),
            FullName = app.Configuration["Owner:Name"] ?? "Mess Owner",
            Role = UserRole.Owner,
        };
        UserAccount.SetPassword(scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>(), owner, password);
        unitOfWork.Users.Add(owner);
        await unitOfWork.SaveChangesAsync();
        app.Logger.LogInformation("Created the owner account {Username}", owner.Username);
    }
}
