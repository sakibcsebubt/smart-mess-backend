namespace SmartMess.Application.Mappers.Bazar;

public static class BazarMapper
{
    public static BazarDto ToDto(BazarTransaction t) => new(
        t.Id, t.Date, ToPerson(t.PurchasedBy), ToPerson(t.PaidBy), t.PaymentMethod, t.Notes, t.ReceiptId, t.Total,
        t.Items.OrderBy(i => i.Id).Select(i => new BazarItemDto(i.Name, i.CategoryId, i.Category.Name, i.Quantity, i.Unit, i.UnitPrice, i.Total)).ToList());

    public static PersonDto? ToPerson(Member? m) => m is null ? null : new PersonDto(m.Id, m.FullName);
}
