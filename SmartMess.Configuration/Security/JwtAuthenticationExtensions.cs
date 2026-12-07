using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace SmartMess.Configuration.Security;

public static class JwtAuthenticationExtensions
{
    public static void AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>().BindConfiguration(JwtOptions.Section);
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<IOptions<JwtOptions>>((options, jwt) =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = JwtOptions.Issuer,
                ValidAudience = JwtOptions.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(jwt.Value.Key()),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                RoleClaimType = AppClaimTypes.Role,
                NameClaimType = AppClaimTypes.Name,
                ClockSkew = TimeSpan.FromMinutes(1),
            };
            options.Events = new JwtBearerEvents { OnTokenValidated = CheckSessionAsync };
        });

        // Endpoints are owner only unless they carry [MembersAllowed] or [AllowAnonymous].
        services.AddAuthorizationBuilder()
            .AddPolicy(AuthPolicies.SignedIn, policy => policy.RequireAuthenticatedUser())
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireRole(nameof(UserRole.Owner)).Build());
    }

    /// <summary>Runs on every request, so a reset password or deactivated account takes effect at once.</summary>
    private static async Task CheckSessionAsync(TokenValidatedContext context)
    {
        var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
        if (!int.TryParse(context.Principal!.FindFirstValue(AppClaimTypes.UserId), out var id)
            || !Guid.TryParse(context.Principal!.FindFirstValue(AppClaimTypes.SecurityStamp), out var stamp)
            || !await auth.IsSessionValidAsync(id, stamp))
            context.Fail("The session has ended.");
    }
}
