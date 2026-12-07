using static SmartMess.Application.Mappers.Bills.BillMapper;

namespace SmartMess.Application.Services.Implementations.Bills;

/// <summary>House rent, Khala salary and utility/household expenses.</summary>
public class BillService(IUnitOfWork unitOfWork, MessContext mess, Recorder recorder, IFileService files, ISettlementService settlements, IUserContext user) : IBillService
{
    /// <summary>With a month: that month with shares, plus older unpaid bills. Without: the whole history.</summary>
    public async Task<BillListDto> ListAsync(BillKind kind, string? month)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            var all = await unitOfWork.Bills.GetByKindAsync(kind);
            return Summarize(all.Select(b => ToDto(b, null)).ToList(), []);
        }

        var period = await mess.ParsePeriodAsync(month);
        var bills = await unitOfWork.Bills.GetByMonthAsync(kind, period.Key);
        var earlier = await unitOfWork.Bills.GetUnpaidBeforeAsync(kind, period.Key);
        var result = await settlements.CalculateAsync(period);
        return Summarize(bills.Select(b => ToDto(b, result)).ToList(), earlier.Select(b => ToDto(b, null)).ToList());
    }

    public Task<BillDto> CreateAsync(BillRequest request) => recorder.WriteAsync(async () =>
    {
        var period = await mess.ParsePeriodAsync(request.Month);
        var payee = request.Payee?.Trim() ?? "";
        if (request.Kind == BillKind.Rent && await unitOfWork.Bills.RentExistsAsync(period.Key))
            throw AppException.Conflict("duplicate", $"The rent of {period.Label} is already recorded. Edit it instead.");
        if (request.Kind == BillKind.Khala && await unitOfWork.Bills.KhalaExistsAsync(period.Key, payee))
            throw AppException.Conflict("duplicate", $"The salary of {payee} for {period.Label} is already recorded. Edit it instead.");
        if (request.Kind == BillKind.Utility && !request.ConfirmDuplicate)
            Lookup.StopDuplicate(await unitOfWork.Bills.UtilityExistsAsync(period.Key, request.CategoryId, request.BaseAmount), "bill");

        var entity = new Bill { Kind = request.Kind, CreatedAt = mess.Now, CreatedById = user.Id };
        await ApplyAsync(entity, request, period);
        unitOfWork.Bills.Add(entity);
        await unitOfWork.SaveChangesAsync();
        var dto = await ReadAsync(entity.Id);
        recorder.Log(ModuleOf(entity.Kind), LogAction.Created, entity.Id, $"{dto.Label} of {dto.Total:0.##} for {period.Label} added", after: ForLog(dto));
        return dto;
    });

    public Task<BillDto> UpdateAsync(int id, BillRequest request) => recorder.WriteAsync(async () =>
    {
        var entity = await FindAsync(id);
        if (entity.Kind != request.Kind) throw AppException.Invalid("The kind of a bill cannot change.");
        var before = ToDto(entity, null);
        await mess.EnsureOpenAsync(new Period(entity.Period));
        var period = await mess.ParsePeriodAsync(request.Month);
        await ApplyAsync(entity, request, period);
        if (entity.Total < before.Paid) throw AppException.Invalid("The total is less than what has already been paid.");
        await unitOfWork.SaveChangesAsync();
        var dto = await ReadAsync(id);
        recorder.Log(ModuleOf(entity.Kind), LogAction.Updated, id, $"{dto.Label} for {period.Label} updated", ForLog(before), ForLog(dto), request.Reason);
        if (before.Total != dto.Total)
            await recorder.NotifyEveryoneAsync(NotificationType.ExpenseUpdated, $"{dto.Label} updated",
                $"{period.Label}: {before.Total:#,0.##} changed to {dto.Total:#,0.##} {(await mess.SettingsAsync()).Currency}.");
        return dto;
    });

    public Task DeleteAsync(int id, string? reason) => recorder.WriteAsync(async () =>
    {
        reason = Recorder.RequireReason(reason);
        var entity = await FindAsync(id);
        await mess.EnsureOpenAsync(new Period(entity.Period));
        if (entity.Payouts.Count > 0) throw AppException.Conflict("has_payments", "Delete the recorded payments of this bill first.");
        entity.DeletedAt = mess.Now;
        var dto = ToDto(entity, null);
        recorder.Log(ModuleOf(entity.Kind), LogAction.Deleted, id, $"{dto.Label} of {dto.Total:0.##} deleted", before: ForLog(dto), reason: reason);
    });

    /// <summary>Records money paid to the landlord, Khala or company. The bill's month may already be closed.</summary>
    public Task<BillDto> AddPayoutAsync(int billId, PayoutRequest request) => recorder.WriteAsync(async () =>
    {
        var bill = await FindAsync(billId);
        await mess.EnsureOpenAsync(request.Date);
        await mess.EnsureNotFutureAsync(request.Date);
        var due = bill.Total - bill.Payouts.Sum(p => p.Amount);
        if (request.Amount > due) throw AppException.Invalid($"Only {due:0.##} is still due.");
        var payout = new BillPayout
        {
            BillId = billId,
            Date = request.Date,
            Amount = request.Amount,
            PaymentMethod = await mess.CheckMethodAsync(request.PaymentMethod),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            CreatedAt = mess.Now,
            CreatedById = user.Id,
        };
        unitOfWork.Bills.AddPayout(payout);
        await unitOfWork.SaveChangesAsync();
        recorder.Log(ModuleOf(bill.Kind), LogAction.Created, payout.Id, $"{payout.Amount:0.##} paid for {Label(bill)}, {new Period(bill.Period).Label}", after: ToDto(payout));
        return await ReadAsync(billId);
    });

    public Task DeletePayoutAsync(int id, string? reason) => recorder.WriteAsync(async () =>
    {
        reason = Recorder.RequireReason(reason);
        var payout = await unitOfWork.Bills.FindPayoutAsync(id) ?? throw AppException.NotFound("The payment");
        await mess.EnsureOpenAsync(payout.Date);
        payout.DeletedAt = mess.Now;
        recorder.Log(ModuleOf(payout.Bill.Kind), LogAction.Deleted, id, $"Payment of {payout.Amount:0.##} for {Label(payout.Bill)} deleted", before: ToDto(payout), reason: reason);
    });

    private async Task ApplyAsync(Bill entity, BillRequest request, Period period)
    {
        await mess.EnsureOpenAsync(period);
        await files.EnsureExistsAsync(request.ReceiptId);
        if (request.Kind == BillKind.Utility)
        {
            var category = await unitOfWork.ExpenseCategories.FindByIdAsync(request.CategoryId!);
            if (category is null || category.Group == CategoryGroup.Bazar || (!category.IsActive && entity.CategoryId != category.Id))
                throw AppException.Invalid("Choose a utility or household category.");
            entity.CategoryId = category.Id;
        }
        entity.Period = period.Key;
        entity.Date = request.Date;
        entity.DueDate = request.DueDate;
        entity.Payee = request.Payee?.Trim() ?? "";
        entity.BaseAmount = request.BaseAmount;
        entity.AdditionalAmount = request.AdditionalAmount;
        entity.Total = request.BaseAmount + request.AdditionalAmount;
        entity.ShareRule = request.ShareRule;
        entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        entity.ReceiptId = request.ReceiptId;

        // Update shares in place, because the (bill, member) pair is unique.
        var wanted = request.ShareRule == ShareRule.Custom
            ? request.Shares!.Where(s => s.Amount > 0).ToDictionary(s => s.MemberId, s => s.Amount)
            : [];
        var ids = wanted.Keys.ToList();
        if (await unitOfWork.Members.CountByIdsAsync(ids) != ids.Count) throw AppException.Invalid("A member in the shares was not found.");
        entity.Shares.RemoveAll(s => !wanted.ContainsKey(s.MemberId));
        foreach (var (memberId, amount) in wanted)
        {
            var share = entity.Shares.SingleOrDefault(s => s.MemberId == memberId);
            if (share is null) entity.Shares.Add(share = new BillShare { MemberId = memberId });
            share.Amount = amount;
        }
    }

    private async Task<Bill> FindAsync(int id) =>
        await unitOfWork.Bills.FindFullAsync(id) ?? throw AppException.NotFound("The bill");

    private async Task<BillDto> ReadAsync(int id)
    {
        var bill = await FindAsync(id);
        return ToDto(bill, await settlements.CalculateAsync(new Period(bill.Period)));
    }

    private static BillListDto Summarize(List<BillDto> bills, List<BillDto> earlier) =>
        new(bills.Sum(b => b.Total), bills.Sum(b => b.Paid), bills.Sum(b => b.Due), earlier.Sum(b => b.Due), bills, earlier);

    private static string ModuleOf(BillKind kind) => kind switch
    {
        BillKind.Rent => "House Rent",
        BillKind.Khala => "Khala Bill",
        _ => "Utility & Expenses",
    };
}
