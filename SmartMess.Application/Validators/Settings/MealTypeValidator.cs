using FluentValidation;

namespace SmartMess.Application.Validators.Settings;

public class MealTypeValidator : AbstractValidator<MealTypeRequest>
{
    public MealTypeValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
}
