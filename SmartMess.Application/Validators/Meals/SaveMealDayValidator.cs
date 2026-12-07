using FluentValidation;

namespace SmartMess.Application.Validators.Meals;

public class SaveMealDayValidator : AbstractValidator<SaveMealDayRequest>
{
    public SaveMealDayValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Entries).NoEmptyEntries();
        RuleFor(x => x.Date).SensibleDate();
        RuleFor(x => x.Reason).MaximumLength(300);
        RuleFor(x => x.Entries).NotNull();
        RuleForEach(x => x.Entries).ChildRules(e => e.RuleFor(x => x.Quantity)
            .InclusiveBetween(0, 20)
            .Must(q => q * 2 == decimal.Truncate(q * 2)).WithMessage("Meals can be entered in steps of 0.5."));
        RuleFor(x => x.Entries)
            .Must(e => e.DistinctBy(x => (x.MemberId, x.MealTypeId)).Count() == e.Count).When(x => x.Entries is not null)
            .WithMessage("The same meal was entered twice.");
    }
}
