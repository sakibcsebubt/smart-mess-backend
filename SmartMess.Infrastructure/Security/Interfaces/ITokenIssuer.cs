namespace SmartMess.Infrastructure.Security.Interfaces;

public interface ITokenIssuer
{
    (string Token, DateTimeOffset ExpiresAt) Issue(User user);
}
