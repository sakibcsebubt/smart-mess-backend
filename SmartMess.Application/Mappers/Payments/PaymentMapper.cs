namespace SmartMess.Application.Mappers.Payments;

public static class PaymentMapper
{
    /// <summary>How much a payment lowers the member's balance.</summary>
    public static decimal Effect(MemberPayment p) => p.Type == PaymentType.Refund ? -p.Amount : p.Amount;

    public static string Name(PaymentType type) => type switch
    {
        PaymentType.MonthlyAdvance => "Monthly advance",
        PaymentType.MealPayment => "Meal payment",
        PaymentType.RentPayment => "House rent payment",
        PaymentType.KhalaPayment => "Khala bill payment",
        PaymentType.UtilityPayment => "Utility payment",
        PaymentType.AdditionalCollection => "Additional collection",
        PaymentType.BazarAllocation => "Bazar deposit allocation",
        _ => type.ToString(),
    };

    public static PaymentDto ToDto(MemberPayment p) => new(p.Id, p.MemberId, p.Member.FullName, p.Date, p.Type, p.Amount, p.PaymentMethod, p.Description);
}
