namespace SmartMess.Domain.Calculation;

public record SettlementBillInput(
    int Id, BillKind Kind, CategoryGroup? Group, string Label, decimal Total, ShareRule Rule,
    bool CategoryInMealRate, IReadOnlyDictionary<int, decimal> CustomShares);
