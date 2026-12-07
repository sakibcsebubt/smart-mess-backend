using FluentValidation;

namespace SmartMess.Application.Validators.Common;

internal static class MemberRules
{
    public static IRuleBuilderOptions<T, string> Phone<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().Matches(@"^\+?[0-9][0-9 \-]{5,18}$").WithMessage("Enter a valid phone number.");

    public static IRuleBuilderOptions<T, string> Username<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().Matches(@"^[A-Za-z0-9._\-]{3,50}$").WithMessage("Use 3 to 50 letters, digits, dots, dashes or underscores for the username.");
}
