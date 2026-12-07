namespace SmartMess.Application.Services.Interfaces.Auth;

public interface IUserContext
{
    int Id { get; }
    string Name { get; }
    bool IsOwner { get; }
    int? MemberId { get; }
}
