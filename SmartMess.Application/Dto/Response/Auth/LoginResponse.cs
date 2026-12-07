namespace SmartMess.Application.Dto.Response.Auth;

public record LoginResponse(string Token, DateTimeOffset ExpiresAt, UserDto User);
