namespace SmartMess.Application.Dto.Response.Meals;

public record MealMonthDto(
    string Month, DateOnly Start, DateOnly End, decimal Total, IReadOnlyList<MealTypeDto> MealTypes,
    IReadOnlyList<MemberMealTotal> Members, IReadOnlyList<DayMealTotal> Days, IReadOnlyList<DatedMealEntry> Entries);
