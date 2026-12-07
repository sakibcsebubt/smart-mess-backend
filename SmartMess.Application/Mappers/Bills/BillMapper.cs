namespace SmartMess.Application.Mappers.Bills;

public static class BillMapper
{
    /// <summary>Shares come from the settlement when given, so this screen and the statements can never disagree.</summary>
    public static BillDto ToDto(Bill b, SettlementResult? result)
    {
        var paid = b.Payouts.Sum(p => p.Amount);
        var shares = result is null
            ? b.Shares.Select(s => new BillShareDto(s.MemberId, s.Member.FullName, s.Amount, "Custom share")).ToList()
            : result.Members.SelectMany(m => m.Charges.Where(c => c.BillId == b.Id).Select(c => new BillShareDto(m.MemberId, m.Name, c.Amount, c.Basis))).ToList();
        return new BillDto(b.Id, b.Kind, new Period(b.Period).ToString(), b.Date, b.DueDate, b.CategoryId, Label(b), b.Payee,
            b.BaseAmount, b.AdditionalAmount, b.Total, b.ShareRule, b.Notes, b.ReceiptId, paid, b.Total - paid,
            paid == 0 ? BillStatus.Unpaid : paid < b.Total ? BillStatus.Partial : BillStatus.Paid,
            InMealRate: result is { Members.Count: > 0 } && shares.Count == 0 && b.Kind != BillKind.Rent,
            shares, b.Payouts.OrderBy(p => p.Date).ThenBy(p => p.Id).Select(ToDto).ToList());
    }

    public static PayoutDto ToDto(BillPayout p) => new(p.Id, p.Date, p.Amount, p.PaymentMethod, p.Notes);

    public static object ForLog(BillDto b) => new
    {
        b.Label, b.Month, b.Date, b.DueDate, b.Payee, b.BaseAmount, b.AdditionalAmount, b.Total, b.ShareRule, b.Notes,
        Shares = b.ShareRule == ShareRule.Custom ? b.Shares.Select(s => new { s.Name, s.Amount }) : null,
    };

    public static string Label(Bill b) => b.Kind switch
    {
        BillKind.Rent => "House rent",
        BillKind.Khala => "Khala salary",
        _ => b.Category!.Name,
    };
}
