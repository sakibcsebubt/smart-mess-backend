namespace SmartMess.Application.Dto.Request.Members;

public record UpdateMemberRequest(
    string FullName, string Phone, string? Email, string? Address, Guid? PhotoId,
    DateOnly JoiningDate, DateOnly? LeavingDate, string? Username, string? Reason);
