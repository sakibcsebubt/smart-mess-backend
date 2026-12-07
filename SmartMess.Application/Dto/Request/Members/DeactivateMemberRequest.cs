namespace SmartMess.Application.Dto.Request.Members;

public record DeactivateMemberRequest(DateOnly? LeavingDate, string? Reason);
