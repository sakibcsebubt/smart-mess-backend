namespace SmartMess.Application.Mappers.Members;

public static class MemberMapper
{
    public static MemberDto ToDto(Member m) => new(
        m.Id, m.FullName, m.Phone, m.Email, m.Address, m.PhotoId, m.JoiningDate, m.LeavingDate, m.IsActive,
        m.User?.Username, m.User?.Role == UserRole.Owner, m.User?.LastLoginAt);
}
