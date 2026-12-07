namespace SmartMess.Application.Dto.Response.Meals;

/// <param name="Previous">Entries of the day before, for the copy button.</param>
public record MealDayDto(
    DateOnly Date, bool IsSaved, bool IsLocked, IReadOnlyList<MealTypeDto> MealTypes,
    IReadOnlyList<PersonDto> Members, IReadOnlyList<MealEntry> Entries, IReadOnlyList<MealEntry> Previous, decimal Total);
