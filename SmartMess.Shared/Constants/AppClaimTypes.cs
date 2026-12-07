namespace SmartMess.Shared.Constants;

public static class AppClaimTypes
{
    public const string UserId = "sub";
    public const string Name = "name";
    public const string Role = "role";
    public const string MemberId = "member";

    /// <summary>Compared with the database on every request, so ended sessions stop working at once.</summary>
    public const string SecurityStamp = "stamp";
}
