namespace SmartMess.Domain.Calculation;

public record SettlementInput(
    Period Period,
    DateOnly Start,
    DateOnly End,
    IReadOnlyList<SettlementMemberInput> Members,
    IReadOnlyList<BazarCategoryTotal> Bazar,
    IReadOnlyList<SettlementBillInput> Bills,
    bool KhalaInMealRate,
    FundSummary Fund);
