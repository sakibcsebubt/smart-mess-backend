namespace SmartMess.Application.Mappers.Settings;

public static class SettingsMapper
{
    public static SettingsDto ToDto(SystemSettings s) => new(
        s.MessName, s.MessAddress, s.Currency, s.TimeZone, s.MonthStartDay,
        s.RentShareRule, s.KhalaShareRule, s.UtilityShareRule, s.KhalaInMealRate, s.PaymentMethods.ToList());

    public static CategoryDto ToDto(ExpenseCategory c) => new(c.Id, c.Name, c.Group, c.IncludeInMealRate, c.IsActive);

    public static MealTypeDto ToDto(MealType t) => new(t.Id, t.Name, t.SortOrder, t.IsActive);
}
