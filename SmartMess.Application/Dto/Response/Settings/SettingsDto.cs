namespace SmartMess.Application.Dto.Response.Settings;

public record SettingsDto(
    string MessName, string? MessAddress, string Currency, string TimeZone, int MonthStartDay,
    ShareRule RentShareRule, ShareRule KhalaShareRule, ShareRule UtilityShareRule, bool KhalaInMealRate,
    IReadOnlyList<string> PaymentMethods);
