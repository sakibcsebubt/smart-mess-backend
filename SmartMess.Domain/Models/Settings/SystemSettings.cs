namespace SmartMess.Domain.Models.Settings;

public class SystemSettings
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;
    public string MessName { get; set; } = "My Mess";
    public string? MessAddress { get; set; }
    public string Currency { get; set; } = "BDT";
    public string TimeZone { get; set; } = "Asia/Dhaka";
    public int MonthStartDay { get; set; } = 1;
    public ShareRule RentShareRule { get; set; } = ShareRule.ByDays;
    public ShareRule KhalaShareRule { get; set; } = ShareRule.ByDays;
    public ShareRule UtilityShareRule { get; set; } = ShareRule.ByDays;
    public bool KhalaInMealRate { get; set; }
    public List<string> PaymentMethods { get; set; } = ["Cash", "bKash", "Nagad", "Bank"];
}
