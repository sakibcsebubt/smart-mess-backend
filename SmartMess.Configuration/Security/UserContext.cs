using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace SmartMess.Configuration.Security;

/// <summary>Reads the signed-in user from the token of the request.</summary>
public class UserContext(IHttpContextAccessor accessor) : IUserContext
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public int Id => int.Parse(Principal?.FindFirstValue(AppClaimTypes.UserId) ?? throw new InvalidOperationException("No signed-in user."));
    public string Name => Principal?.FindFirstValue(AppClaimTypes.Name) ?? "System";
    public bool IsOwner => Principal?.IsInRole(nameof(UserRole.Owner)) ?? false;
    public int? MemberId => int.TryParse(Principal?.FindFirstValue(AppClaimTypes.MemberId), out var id) ? id : null;
}
