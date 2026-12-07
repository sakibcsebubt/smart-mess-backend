using FluentValidation;

namespace SmartMess.Application.Validators.Members;

public class UpdateMemberValidator : AbstractValidator<UpdateMemberRequest>
{
    public UpdateMemberValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Phone).Phone();
        RuleFor(x => x.Email).EmailAddress().MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.Address).MaximumLength(300);
        RuleFor(x => x.JoiningDate).SensibleDate();
        RuleFor(x => x.LeavingDate).GreaterThanOrEqualTo(x => x.JoiningDate).WithMessage("The leaving date is before the joining date.");
        RuleFor(x => x.Username!).Username().When(x => x.Username is not null);
        RuleFor(x => x.Reason).MaximumLength(300);
    }
}
