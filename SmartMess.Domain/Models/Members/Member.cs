namespace SmartMess.Domain.Models.Members;

public class Member
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public Guid? PhotoId { get; set; }
    public StoredFile? Photo { get; set; }
    public DateOnly JoiningDate { get; set; }

    /// <summary>Last day in the mess, inclusive.</summary>
    public DateOnly? LeavingDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public User? User { get; set; }
}
