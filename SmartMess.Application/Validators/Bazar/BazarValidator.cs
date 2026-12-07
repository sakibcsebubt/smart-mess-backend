using FluentValidation;

namespace SmartMess.Application.Validators.Bazar;

public class BazarValidator : AbstractValidator<BazarRequest>
{
    public BazarValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Items).NoEmptyEntries();
        RuleFor(x => x.Date).SensibleDate();
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Notes).MaximumLength(300);
        RuleFor(x => x.Reason).MaximumLength(300);
        RuleFor(x => x.Items).NotEmpty().WithMessage("Add at least one item.").Must(i => i is null || i.Count <= 100).WithMessage("Use at most 100 items.");
        RuleForEach(x => x.Items).ChildRules(i =>
        {
            i.RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            i.RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(100_000)
                .Must(q => decimal.Round(q, 3) == q).WithMessage("Use at most three decimal places for the quantity.");
            i.RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
            i.RuleFor(x => x.UnitPrice).Amount();
        });
    }
}
