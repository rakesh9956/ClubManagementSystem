using ClubManagementSystem.Application.DTOs.Members;
using FluentValidation;

namespace ClubManagementSystem.Application.Validators;

public class UpdateMemberValidator : AbstractValidator<UpdateMemberDto>
{
    public UpdateMemberValidator()
    {
        RuleFor(x => x.MemberNumber)
            .NotEmpty().WithMessage("Member number is required.")
            .MaximumLength(20);

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(256);

        RuleFor(x => x.Phone)
            .MaximumLength(20);

        RuleFor(x => x.JoinDate)
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Join date cannot be in the future.");

        RuleFor(x => x.ExpirationDate)
            .GreaterThanOrEqualTo(x => x.JoinDate)
            .When(x => x.ExpirationDate.HasValue)
            .WithMessage("Expiration date must be on or after join date.");
    }
}
