namespace SmartMess.Application.Dto.Request.Settings;

public record MealTypeRequest(string Name, int SortOrder, bool IsActive = true);
