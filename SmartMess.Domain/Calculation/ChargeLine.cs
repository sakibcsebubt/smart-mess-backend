namespace SmartMess.Domain.Calculation;

public record ChargeLine(int? BillId, ChargeKind Kind, string Label, decimal Total, decimal Amount, string Basis);
