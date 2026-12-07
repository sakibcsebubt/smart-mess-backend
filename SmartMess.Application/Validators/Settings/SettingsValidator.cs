using FluentValidation;

namespace SmartMess.Application.Validators.Settings;

public class SettingsValidator : AbstractValidator<SettingsDto>
{
    public SettingsValidator()
    {
        RuleFor(x => x.MessName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MessAddress).MaximumLength(300);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
        RuleFor(x => x.TimeZone).NotEmpty().Must(z => TimeZoneInfo.TryFindSystemTimeZoneById(z ?? "", out _)).WithMessage("Unknown time zone.");
        RuleFor(x => x.MonthStartDay).InclusiveBetween(1, 28);
        RuleFor(x => x.RentShareRule).IsInEnum().NotEqual(ShareRule.Custom);
        RuleFor(x => x.KhalaShareRule).IsInEnum().NotEqual(ShareRule.Custom);
        RuleFor(x => x.UtilityShareRule).IsInEnum().NotEqual(ShareRule.Custom);
        RuleFor(x => x.PaymentMethods).NotEmpty().Must(p => p is null || p.Count <= 20).WithMessage("Use at most 20 payment methods.");
        RuleForEach(x => x.PaymentMethods).NotEmpty().MaximumLength(30);
    }
}
