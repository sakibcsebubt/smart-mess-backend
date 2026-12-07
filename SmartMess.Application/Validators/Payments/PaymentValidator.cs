using FluentValidation;

namespace SmartMess.Application.Validators.Payments;

public class PaymentValidator : AbstractValidator<PaymentRequest>
{
    public PaymentValidator()
    {
        RuleFor(x => x.Date).SensibleDate();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Description).MaximumLength(300);
        RuleFor(x => x.Reason).MaximumLength(300);
        When(x => x.Type == PaymentType.Adjustment, () =>
        {
            RuleFor(x => x.Amount).NotEqual(0).InclusiveBetween(-100_000_000, 100_000_000)
                .Must(v => decimal.Round(v, 2) == v).WithMessage("Use at most two decimal places.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Describe what the adjustment is for.");
        }).Otherwise(() => RuleFor(x => x.Amount).Amount());
    }
}
