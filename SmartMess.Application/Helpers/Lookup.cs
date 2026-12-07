namespace SmartMess.Application.Helpers;

/// <summary>Small existence checks shared by the financial services.</summary>
public static class Lookup
{
    public static async Task<string> MemberNameAsync(this IUnitOfWork unitOfWork, int id) =>
        await unitOfWork.Members.GetNameAsync(id) ?? throw AppException.Invalid("The member was not found.");

    public static async Task<string> CheckMethodAsync(this MessContext mess, string method, string? unchanged = null) =>
        method == unchanged || (await mess.SettingsAsync()).PaymentMethods.Contains(method) ? method : throw AppException.Invalid("Unknown payment method.");

    public static void StopDuplicate(bool exists, string what)
    {
        if (exists) throw AppException.Conflict("possible_duplicate", $"The same {what} is already recorded. Save it again only if this is a second one.");
    }
}
