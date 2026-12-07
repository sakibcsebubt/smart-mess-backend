namespace SmartMess.Application.Mappers.Deposits;

public static class DepositMapper
{
    public static DepositDto ToDto(BazarDeposit d) => new(d.Id, d.MemberId, d.Member.FullName, d.Kind, d.Date, d.Amount, d.PaymentMethod, d.Description);
}
