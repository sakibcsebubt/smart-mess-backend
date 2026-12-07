namespace SmartMess.Application.Dto.Response.Settings;

/// <summary>Settings plus the lists every form needs.</summary>
public record SetupDto(
    SettingsDto Settings, IReadOnlyList<CategoryDto> Categories, IReadOnlyList<MealTypeDto> MealTypes,
    DateOnly Today, string CurrentMonth, string? LastClosedMonth);
