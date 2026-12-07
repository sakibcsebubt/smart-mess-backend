namespace SmartMess.Application.Dto.Response.Members;

public record MemberDto(
    int Id, string FullName, string Phone, string? Email, string? Address, Guid? PhotoId,
    DateOnly JoiningDate, DateOnly? LeavingDate, bool IsActive, string? Username, bool IsOwner, DateTimeOffset? LastLoginAt);
