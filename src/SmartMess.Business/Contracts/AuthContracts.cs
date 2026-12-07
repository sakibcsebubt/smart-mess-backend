using FluentValidation;
using SmartMess.Data.Entities;

namespace SmartMess.Business.Contracts;

public record LoginRequest(string Username, string Password);
public record LoginResponse(string Token, DateTimeOffset ExpiresAt, UserDto User);
public record UserDto(int Id, string Username, string FullName, UserRole Role, int? MemberId, Guid? PhotoId);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(100);
    }
}

public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NewPassword).Password();
    }
}

public static class SharedRules
{
    public static IRuleBuilderOptions<T, string> Password<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MinimumLength(8).MaximumLength(100);

    public static IRuleBuilderOptions<T, decimal> Amount<T>(this IRuleBuilder<T, decimal> rule) =>
        rule.GreaterThan(0).LessThanOrEqualTo(100_000_000)
            .Must(v => decimal.Round(v, 2) == v).WithMessage("Use at most two decimal places.");

    /// <summary>Put it first and stop on failure, because the rules after it read the entries.</summary>
    public static IRuleBuilderOptions<T, IReadOnlyList<TItem>?> NoEmptyEntries<T, TItem>(this IRuleBuilder<T, IReadOnlyList<TItem>?> rule) =>
        rule.Must(list => list is null || list.All(item => item is not null)).WithMessage("The list contains an empty entry.");

    public static IRuleBuilderOptions<T, DateOnly> SensibleDate<T>(this IRuleBuilder<T, DateOnly> rule) =>
        rule.Must(d => d.Year is >= 2015 and <= 2100).WithMessage("Enter a valid date.");
}
