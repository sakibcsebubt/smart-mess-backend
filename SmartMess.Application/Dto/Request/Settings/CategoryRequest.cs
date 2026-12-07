namespace SmartMess.Application.Dto.Request.Settings;

public record CategoryRequest(string Name, CategoryGroup Group, bool IncludeInMealRate, bool IsActive = true);
