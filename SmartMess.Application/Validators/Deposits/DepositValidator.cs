using FluentValidation;

namespace SmartMess.Application.Validators.Deposits;

public class DepositValidator : AbstractValidator<DepositRequest>
{
    public DepositValidator()
    {
        RuleFor(x => x.Date).SensibleDate();
        RuleFor(x => x.Amount).Amount();
        RuleFor(x => x.Kind).IsInEnum();
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Description).MaximumLength(300);
        RuleFor(x => x.Reason).MaximumLength(300);
    }
}
