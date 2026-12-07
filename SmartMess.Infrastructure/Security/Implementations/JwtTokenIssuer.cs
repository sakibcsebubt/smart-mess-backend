using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace SmartMess.Infrastructure.Security.Implementations;

public class JwtTokenIssuer(IOptions<JwtOptions> options, TimeProvider time) : ITokenIssuer
{
    public (string Token, DateTimeOffset ExpiresAt) Issue(User user)
    {
        var now = time.GetUtcNow();
        var expires = now.AddDays(options.Value.Days);
        var claims = new Dictionary<string, object>
        {
            [AppClaimTypes.UserId] = user.Id.ToString(),
            [AppClaimTypes.Name] = user.FullName,
            [AppClaimTypes.Role] = user.Role.ToString(),
            [AppClaimTypes.SecurityStamp] = user.SecurityStamp.ToString(),
        };
        if (user.MemberId is { } memberId) claims[AppClaimTypes.MemberId] = memberId.ToString();
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtOptions.Issuer,
            Audience = JwtOptions.Issuer,
            Claims = claims,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(options.Value.Key()), SecurityAlgorithms.HmacSha256),
        });
        return (token, expires);
    }
}
