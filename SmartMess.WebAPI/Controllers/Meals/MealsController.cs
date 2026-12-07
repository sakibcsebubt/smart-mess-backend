using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Meals;

[ApiController, Route("api/meals")]
public class MealsController(IMealService meals) : ControllerBase
{
    [HttpGet("day")]
    public Task<MealDayDto> Day(DateOnly? date) => meals.GetDayAsync(date);

    [HttpPut("day")]
    public Task<MealDayDto> SaveDay(SaveMealDayRequest request) => meals.SaveDayAsync(request);

    [HttpGet("month"), MembersAllowed]
    public Task<MealMonthDto> Month(string? month, int? memberId) => meals.GetMonthAsync(month, memberId);
}
