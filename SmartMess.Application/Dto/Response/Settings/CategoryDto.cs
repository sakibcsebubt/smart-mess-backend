namespace SmartMess.Application.Dto.Response.Settings;

public record CategoryDto(int Id, string Name, CategoryGroup Group, bool IncludeInMealRate, bool IsActive);
