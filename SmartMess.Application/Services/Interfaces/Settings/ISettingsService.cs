namespace SmartMess.Application.Services.Interfaces.Settings;

public interface ISettingsService
{
    Task<SetupDto> GetAsync();
    Task<SetupDto> UpdateAsync(SettingsDto request);
    Task<CategoryDto> SaveCategoryAsync(int? id, CategoryRequest request);
    Task<MealTypeDto> SaveMealTypeAsync(int? id, MealTypeRequest request);
}
