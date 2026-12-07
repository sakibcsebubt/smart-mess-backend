namespace SmartMess.Application.Dto.Response.Auth;

public record UserDto(int Id, string Username, string FullName, UserRole Role, int? MemberId, Guid? PhotoId);
