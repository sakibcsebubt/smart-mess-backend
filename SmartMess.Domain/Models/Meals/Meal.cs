namespace SmartMess.Domain.Models.Meals;

public class Meal
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public DateOnly Date { get; set; }
    public int MealTypeId { get; set; }
    public MealType MealType { get; set; } = null!;
    public decimal Quantity { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
