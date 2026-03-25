using FluentValidation;

namespace ConsultingCRM.Buisnes.Features.User.CreateUser
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator()
        {
            RuleFor(u => u.FullName)
                .NotNull()
                .NotEmpty()
                .MinimumLength(5)
                .Must(name => name.Replace(" ", "").Length > 0);

            RuleFor(u => u.Email)
                .NotNull()
                .NotEmpty()
                .Must(email => email.Split("@", StringSplitOptions.RemoveEmptyEntries).Length == 2)
                .WithMessage("Incorrect email format");

            RuleFor(u => u.Password)
                .NotNull()
                .NotEmpty()
                .MinimumLength(6);

            RuleFor(u => u.Role)
                .NotNull();
        }
    }
}
