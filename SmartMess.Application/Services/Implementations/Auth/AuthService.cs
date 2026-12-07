using Microsoft.AspNetCore.Identity;
using static SmartMess.Application.Mappers.Auth.AuthMapper;

namespace SmartMess.Application.Services.Implementations.Auth;

public class AuthService(IUnitOfWork unitOfWork, ITokenIssuer tokens, IPasswordHasher<User> hasher, TimeProvider time, IUserContext current) : IAuthService
{
    private const int MaxFailures = 5;
    private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(5);
    private static readonly string DummyHash = new PasswordHasher<User>().HashPassword(null!, Guid.NewGuid().ToString());

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var username = UserAccount.Normalize(request.Username);
        var user = await unitOfWork.Users.FindByUsernameAsync(username);
        var now = time.GetUtcNow();

        if (user?.LockedUntil > now)
            throw new AppException(429, "locked", "Too many failed attempts. Try again in a few minutes.");

        // Hash even when the user is unknown, so the response time does not reveal usernames.
        var valid = hasher.VerifyHashedPassword(user!, user?.PasswordHash ?? DummyHash, request.Password) != PasswordVerificationResult.Failed;
        if (user is null || !valid)
        {
            if (user is not null) await unitOfWork.Users.RegisterFailedLoginAsync(user.Id, MaxFailures, now + LockTime);
            throw new AppException(401, "bad_credentials", "The username or password is wrong.");
        }
        if (!user.IsActive) throw new AppException(403, "inactive", "This account is not active. Contact the mess owner.");

        user.FailedLogins = 0;
        user.LockedUntil = null;
        user.LastLoginAt = now;
        await unitOfWork.SaveChangesAsync();
        return Respond(user);
    }

    public async Task<UserDto> MeAsync() =>
        ToDto(await CurrentAsync());

    /// <summary>Ends all other sessions and returns a new token for this one.</summary>
    public async Task<LoginResponse> ChangePasswordAsync(ChangePasswordRequest request)
    {
        var user = await CurrentAsync();
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
            throw AppException.Invalid("The current password is wrong.");
        UserAccount.SetPassword(hasher, user, request.NewPassword);
        await unitOfWork.SaveChangesAsync();
        return Respond(user);
    }

    public Task<bool> IsSessionValidAsync(int userId, Guid stamp) =>
        unitOfWork.Users.IsSessionValidAsync(userId, stamp);

    private async Task<User> CurrentAsync() =>
        await unitOfWork.Users.FindWithMemberAsync(current.Id) ?? throw AppException.NotFound("The account");

    private LoginResponse Respond(User user)
    {
        var (token, expiresAt) = tokens.Issue(user);
        return new LoginResponse(token, expiresAt, ToDto(user));
    }

}
