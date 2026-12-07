using Microsoft.AspNetCore.Identity;

namespace SmartMess.Application.Helpers;

public static class UserAccount
{
    public static string Normalize(string username) => username.Trim().ToLowerInvariant();

    /// <summary>Also ends all sessions and removes a lock.</summary>
    public static void SetPassword(IPasswordHasher<User> hasher, User user, string password)
    {
        user.PasswordHash = hasher.HashPassword(user, password);
        user.SecurityStamp = Guid.NewGuid();
        user.FailedLogins = 0;
        user.LockedUntil = null;
    }
}
