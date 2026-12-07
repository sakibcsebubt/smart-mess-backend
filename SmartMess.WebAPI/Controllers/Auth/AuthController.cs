using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Auth;

[ApiController, Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login"), AllowAnonymous]
    public Task<LoginResponse> Login(LoginRequest request) => auth.LoginAsync(request);

    [HttpGet("me"), MembersAllowed]
    public Task<UserDto> Me() => auth.MeAsync();

    [HttpPost("change-password"), MembersAllowed]
    public Task<LoginResponse> ChangePassword(ChangePasswordRequest request) => auth.ChangePasswordAsync(request);
}
