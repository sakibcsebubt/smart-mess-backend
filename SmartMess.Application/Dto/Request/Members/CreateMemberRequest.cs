namespace SmartMess.Application.Dto.Request.Members;

/// <param name="LinkToOwner">The signed-in owner also eats in the mess. No separate login is created.</param>
public record CreateMemberRequest(
    string FullName, string Phone, string? Email, string? Address, Guid? PhotoId, DateOnly JoiningDate,
    string? Username, string? Password, bool LinkToOwner = false);
