namespace SmartMess.Application.Helpers;

public static class UserContextExtensions
{
    /// <summary>Owners may ask for anyone (or everyone). Members always get themselves.</summary>
    public static int? ScopeMember(this IUserContext user, int? requested)
    {
        if (user.IsOwner) return requested;
        if (user.MemberId is not { } own || (requested is not null && requested != own)) throw AppException.Forbidden();
        return own;
    }
}
