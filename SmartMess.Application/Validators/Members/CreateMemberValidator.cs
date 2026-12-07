using FluentValidation;

namespace SmartMess.Application.Validators.Members;

public class CreateMemberValidator : AbstractValidator<CreateMemberRequest>
{
    public CreateMemberValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Phone).Phone();
        RuleFor(x => x.Email).EmailAddress().MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.Address).MaximumLength(300);
        RuleFor(x => x.JoiningDate).SensibleDate();
        When(x => !x.LinkToOwner, () =>
        {
            RuleFor(x => x.Username!).Username();
            RuleFor(x => x.Password!).Password();
        });
    }
}
