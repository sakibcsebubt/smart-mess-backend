namespace SmartMess.Application.Services.Interfaces.Meals;

public interface IMealService
{
    Task<MealDayDto> GetDayAsync(DateOnly? requested);
    /// <summary>Saves the sheet of one day. Saving it again replaces the quantities, so nothing is counted twice.</summary>
    Task<MealDayDto> SaveDayAsync(SaveMealDayRequest request);
    /// <summary>Everyone sees the totals. Members see only their own daily entries.</summary>
    Task<MealMonthDto> GetMonthAsync(string? month, int? memberId);
}
