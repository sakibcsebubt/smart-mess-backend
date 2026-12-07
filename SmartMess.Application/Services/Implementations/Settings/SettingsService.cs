using static SmartMess.Application.Mappers.Settings.SettingsMapper;

namespace SmartMess.Application.Services.Implementations.Settings;

public class SettingsService(IUnitOfWork unitOfWork, MessContext mess, Recorder recorder) : ISettingsService
{
    private const string Module = "Settings";

    public async Task<SetupDto> GetAsync() => new(
        ToDto(await mess.SettingsAsync()),
        (await unitOfWork.ExpenseCategories.GetAllAsync()).Select(ToDto).ToList(),
        (await unitOfWork.MealTypes.GetAllAsync()).Select(ToDto).ToList(),
        await mess.TodayAsync(), (await mess.CurrentPeriodAsync()).ToString(), (await mess.LastClosedAsync())?.ToString());

    public async Task<SetupDto> UpdateAsync(SettingsDto request)
    {
        await recorder.WriteAsync(async () =>
        {
            var settings = await unitOfWork.Settings.FindAsync();
            var before = ToDto(settings);
            if (request.MonthStartDay != settings.MonthStartDay && await mess.LastClosedAsync() is not null)
                throw AppException.Conflict("month_closed", "The month start day cannot change after a month has been closed.");

            settings.MessName = request.MessName.Trim();
            settings.MessAddress = request.MessAddress?.Trim();
            settings.Currency = request.Currency.ToUpperInvariant();
            settings.TimeZone = request.TimeZone;
            settings.MonthStartDay = request.MonthStartDay;
            settings.RentShareRule = request.RentShareRule;
            settings.KhalaShareRule = request.KhalaShareRule;
            settings.UtilityShareRule = request.UtilityShareRule;
            settings.KhalaInMealRate = request.KhalaInMealRate;
            settings.PaymentMethods = request.PaymentMethods.Select(p => p.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            recorder.Log(Module, LogAction.Updated, null, "Settings updated", before, ToDto(settings));
        });
        mess.ForgetSettings();
        return await GetAsync();
    }

    public Task<CategoryDto> SaveCategoryAsync(int? id, CategoryRequest request) => recorder.WriteAsync(async () =>
    {
        var name = request.Name.Trim();
        if (await unitOfWork.ExpenseCategories.NameExistsAsync(request.Group, name, id))
            throw AppException.Conflict("duplicate", "A category with this name already exists.");

        var category = id is null ? null : await unitOfWork.ExpenseCategories.FindByIdAsync(id) ?? throw AppException.NotFound("The category");
        var before = category is null ? null : ToDto(category);
        if (category is null) unitOfWork.ExpenseCategories.Add(category = new ExpenseCategory { Name = name, Group = request.Group });
        else if (category.Group != request.Group) throw AppException.Invalid("The group of a category cannot change.");

        category.Name = name;
        category.IncludeInMealRate = request.IncludeInMealRate;
        category.IsActive = request.IsActive;
        await unitOfWork.SaveChangesAsync();
        recorder.Log(Module, before is null ? LogAction.Created : LogAction.Updated, category.Id, $"Category {name} saved", before, ToDto(category));
        return ToDto(category);
    });

    public Task<MealTypeDto> SaveMealTypeAsync(int? id, MealTypeRequest request) => recorder.WriteAsync(async () =>
    {
        var name = request.Name.Trim();
        if (await unitOfWork.MealTypes.NameExistsAsync(name, id))
            throw AppException.Conflict("duplicate", "A meal type with this name already exists.");
        if (!request.IsActive && !await unitOfWork.MealTypes.AnyOtherActiveAsync(id))
            throw AppException.Invalid("At least one meal type must stay active.");

        var type = id is null ? null : await unitOfWork.MealTypes.FindByIdAsync(id) ?? throw AppException.NotFound("The meal type");
        var before = type is null ? null : ToDto(type);
        if (type is null) unitOfWork.MealTypes.Add(type = new MealType { Name = name });
        type.Name = name;
        type.SortOrder = request.SortOrder;
        type.IsActive = request.IsActive;
        await unitOfWork.SaveChangesAsync();
        recorder.Log(Module, before is null ? LogAction.Created : LogAction.Updated, type.Id, $"Meal type {name} saved", before, ToDto(type));
        return ToDto(type);
    });

}
