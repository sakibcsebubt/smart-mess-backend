using FluentValidation;

namespace SmartMess.Application.Validators.Settings;

public class CategoryValidator : AbstractValidator<CategoryRequest>
{
    public CategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Group).IsInEnum();
    }
}
