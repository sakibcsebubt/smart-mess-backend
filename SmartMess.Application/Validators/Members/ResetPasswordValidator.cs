using FluentValidation;

namespace SmartMess.Application.Validators.Members;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordValidator() => RuleFor(x => x.NewPassword).Password();
}
