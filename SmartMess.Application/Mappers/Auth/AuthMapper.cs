namespace SmartMess.Application.Mappers.Auth;

public static class AuthMapper
{
    public static UserDto ToDto(User u) => new(u.Id, u.Username, u.FullName, u.Role, u.MemberId, u.Member?.PhotoId);
}
