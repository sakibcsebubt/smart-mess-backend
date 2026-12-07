using FluentValidation;

namespace SmartMess.Application.Validators.Bills;

public class PayoutValidator : AbstractValidator<PayoutRequest>
{
    public PayoutValidator()
    {
        RuleFor(x => x.Date).SensibleDate();
        RuleFor(x => x.Amount).Amount();
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Notes).MaximumLength(300);
    }
}
