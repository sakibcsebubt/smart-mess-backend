namespace SmartMess.Domain.Models.Users;

public class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string FullName { get; set; }
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Changes on password reset or deactivation, which ends existing sessions.</summary>
    public Guid SecurityStamp { get; set; } = Guid.NewGuid();
    public int FailedLogins { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public int? MemberId { get; set; }
    public Member? Member { get; set; }
}
