using static SmartMess.Application.Mappers.Bazar.BazarMapper;

namespace SmartMess.Application.Services.Implementations.Bazar;

public class BazarService(IUnitOfWork unitOfWork, MessContext mess, Recorder recorder, IFileService files, IUserContext user) : IBazarService
{
    private const string Module = "Bazar";
    private const string SharedFund = "Shared fund";

    public async Task<BazarListDto> ListAsync(BazarQuery query)
    {
        var (from, to) = query.From is null && query.To is null
            ? await mess.RangeAsync(await mess.ParsePeriodAsync(query.Month))
            : (query.From ?? DateOnly.MinValue, query.To ?? DateOnly.MaxValue);
        var filter = new BazarFilter(from, to, query.CategoryId, query.MemberId, query.Search);
        var list = (await unitOfWork.Bazar.SearchAsync(filter)).Select(ToDto).ToList();
        return new BazarListDto(list.Sum(t => t.Total), list,
            Group(list.SelectMany(t => t.Items).Where(i => query.CategoryId is null || i.CategoryId == query.CategoryId), i => i.Category, i => i.Total),
            Group(list, t => t.PaidBy?.Name ?? SharedFund, t => t.Total));
    }

    public async Task<BazarDto> GetAsync(int id) => ToDto(await FindAsync(id));

    public Task<BazarDto> CreateAsync(BazarRequest request) => recorder.WriteAsync(async () =>
    {
        var total = request.Items.Sum(LineTotal);
        if (!request.ConfirmDuplicate)
            Lookup.StopDuplicate(await unitOfWork.Bazar.ExistsSameAsync(request.Date, total, request.PurchasedById, request.PaidById), "purchase");

        var entity = new BazarTransaction { PaymentMethod = request.PaymentMethod, CreatedAt = mess.Now, CreatedById = user.Id };
        await ApplyAsync(entity, request);
        unitOfWork.Bazar.Add(entity);
        await unitOfWork.SaveChangesAsync();
        var dto = ToDto(await FindAsync(entity.Id));
        recorder.Log(Module, LogAction.Created, entity.Id, $"Bazar of {dto.Total:0.##} added", after: dto);
        return dto;
    });

    public Task<BazarDto> UpdateAsync(int id, BazarRequest request) => recorder.WriteAsync(async () =>
    {
        var entity = await FindAsync(id);
        var before = ToDto(entity);
        await mess.EnsureOpenAsync(entity.Date);
        await ApplyAsync(entity, request);
        await unitOfWork.SaveChangesAsync();
        var dto = ToDto(await FindAsync(id));
        recorder.Log(Module, LogAction.Updated, id, $"Bazar of {entity.Date:d MMM yyyy} updated", before, dto, request.Reason);
        return dto;
    });

    public Task DeleteAsync(int id, string? reason) => recorder.WriteAsync(async () =>
    {
        reason = Recorder.RequireReason(reason);
        var entity = await FindAsync(id);
        await mess.EnsureOpenAsync(entity.Date);
        entity.DeletedAt = mess.Now;
        recorder.Log(Module, LogAction.Deleted, id, $"Bazar of {entity.Total:0.##} deleted", before: ToDto(entity), reason: reason);
    });

    private async Task ApplyAsync(BazarTransaction entity, BazarRequest request)
    {
        await mess.EnsureOpenAsync(request.Date);
        await mess.EnsureNotFutureAsync(request.Date);
        await files.EnsureExistsAsync(request.ReceiptId);
        if (request.PurchasedById is { } buyer) await unitOfWork.MemberNameAsync(buyer);
        if (request.PaidById is { } payer) await unitOfWork.MemberNameAsync(payer);

        var categories = (await unitOfWork.ExpenseCategories.GetAllAsync()).Where(c => c.Group == CategoryGroup.Bazar).ToDictionary(c => c.Id);
        var used = entity.Items.Select(i => i.CategoryId).ToHashSet();
        foreach (var item in request.Items)
            if (!categories.TryGetValue(item.CategoryId, out var category) || (!category.IsActive && !used.Contains(item.CategoryId)))
                throw AppException.Invalid($"Choose a bazar category for {item.Name}.");

        entity.PaymentMethod = await mess.CheckMethodAsync(request.PaymentMethod, entity.Id == 0 ? null : entity.PaymentMethod);
        entity.Date = request.Date;
        entity.PurchasedById = request.PurchasedById;
        entity.PaidById = request.PaidById;
        entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        entity.ReceiptId = request.ReceiptId;
        entity.Items.Clear();
        entity.Items.AddRange(request.Items.Select(i => new BazarItem
        {
            Name = i.Name.Trim(),
            CategoryId = i.CategoryId,
            Quantity = i.Quantity,
            Unit = i.Unit.Trim(),
            UnitPrice = i.UnitPrice,
            Total = LineTotal(i),
        }));
        entity.Total = entity.Items.Sum(i => i.Total);
        if (entity.Items.Any(i => i.Total <= 0)) throw AppException.Invalid("Every item needs a price above zero.");
        if (entity.Total > 100_000_000) throw AppException.Invalid("The total is too large. Check the quantities and prices.");
    }

    private async Task<BazarTransaction> FindAsync(int id) =>
        await unitOfWork.Bazar.FindFullAsync(id) ?? throw AppException.NotFound("The bazar record");

    private static decimal LineTotal(BazarItemRequest item) => Money.Round(item.Quantity * item.UnitPrice);

    private static List<NamedAmount> Group<T>(IEnumerable<T> rows, Func<T, string> name, Func<T, decimal> amount) =>
        rows.GroupBy(name).Select(g => new NamedAmount(g.Key, g.Sum(amount))).OrderByDescending(x => x.Amount).ToList();

}
