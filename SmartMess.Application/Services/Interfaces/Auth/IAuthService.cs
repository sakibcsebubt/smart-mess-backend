namespace SmartMess.Application.Services.Interfaces.Auth;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<UserDto> MeAsync();
    /// <summary>Ends all other sessions and returns a new token for this one.</summary>
    Task<LoginResponse> ChangePasswordAsync(ChangePasswordRequest request);
    Task<bool> IsSessionValidAsync(int userId, Guid stamp);
}
