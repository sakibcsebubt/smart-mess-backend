namespace SmartMess.Application.Dto.Request.Auth;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
