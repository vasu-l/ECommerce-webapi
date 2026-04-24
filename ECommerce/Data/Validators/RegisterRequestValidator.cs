using ECommerce.Data.Models.DTO;
using FluentValidation;

namespace ECommerce.Data.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                 .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters")
                .MaximumLength(100).WithMessage("Password must not exceed 100 characters")
                .Matches(@"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).+$")
                .WithMessage("Password must contain at least one uppercase letter and one number and one special character");

            RuleFor(x => x.AccountName)
                .NotEmpty().WithMessage("Account name is required")
                .MaximumLength(50).WithMessage("Account name must not exceed 50 characters");


            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Length(10).WithMessage("Phone number must be exactly 10 digits");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("Invalid role selected");


        }

    }
}
