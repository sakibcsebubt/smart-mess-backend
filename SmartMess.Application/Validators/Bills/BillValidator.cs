using FluentValidation;

namespace SmartMess.Application.Validators.Bills;

public class BillValidator : AbstractValidator<BillRequest>
{
    public BillValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Shares).NoEmptyEntries();
        RuleFor(x => x.Kind).IsInEnum();
        RuleFor(x => x.ShareRule).IsInEnum();
        RuleFor(x => x.Month).NotEmpty();
        RuleFor(x => x.Date).SensibleDate();
        RuleFor(x => x.BaseAmount).Amount();
        RuleFor(x => x.AdditionalAmount).InclusiveBetween(0, 100_000_000)
            .Must(v => decimal.Round(v, 2) == v).WithMessage("Use at most two decimal places.");
        RuleFor(x => x.AdditionalAmount).Equal(0).WithMessage("Additional charges are only for rent.").When(x => x.Kind != BillKind.Rent);
        RuleFor(x => x.CategoryId).NotNull().WithMessage("Choose a category.").When(x => x.Kind == BillKind.Utility);
        RuleFor(x => x.Payee).NotEmpty().WithMessage("Enter the Khala's name.").When(x => x.Kind == BillKind.Khala);
        RuleFor(x => x.Payee).MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(300);
        RuleFor(x => x.Reason).MaximumLength(300);
        When(x => x.ShareRule == ShareRule.Custom, () =>
        {
            RuleFor(x => x.Shares).NotEmpty().WithMessage("Enter each member's share.");
            RuleForEach(x => x.Shares).ChildRules(s => s.RuleFor(x => x.Amount).GreaterThanOrEqualTo(0)
                .Must(v => decimal.Round(v, 2) == v).WithMessage("Use at most two decimal places."));
            When(x => x.Shares is not null, () =>
            {
                RuleFor(x => x.Shares!).Must(s => s.DistinctBy(x => x.MemberId).Count() == s.Count).WithMessage("A member appears twice.");
                RuleFor(x => x.Shares!).Must((x, s) => s.Sum(i => i.Amount) == x.BaseAmount + x.AdditionalAmount)
                    .WithMessage("The shares must add up to the total.");
            });
        });
    }
}
