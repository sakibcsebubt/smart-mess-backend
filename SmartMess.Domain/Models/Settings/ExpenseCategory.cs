namespace SmartMess.Domain.Models.Settings;

public class ExpenseCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public CategoryGroup Group { get; set; }
    public bool IncludeInMealRate { get; set; }
    public bool IsActive { get; set; } = true;
}
