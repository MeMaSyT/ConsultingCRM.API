using FluentValidation;

namespace ConsultingCRM.Buisnes.Features.Project.CreateProject
{
    public class CreateProjectValidator : AbstractValidator<CreateProjectCommand>
    {
        public CreateProjectValidator()
        {
            RuleFor(cmd => cmd.Name)
                .NotNull()
                .NotEmpty()
                .MinimumLength(3)
                .Must(name => name.Replace(" ", "").Length > 0);

            RuleFor(cmd => cmd.Description)
                .MaximumLength(5000)
                .Must(name => name == null || name != null && name.Replace(" ", "").Length > 0);

            RuleFor(cmd => cmd.ClientName)
                .NotNull()
                .NotEmpty()
                .MinimumLength(3)
                .Must(name => name.Replace(" ", "").Length > 0);

            RuleFor(cmd => cmd.Deadline)
                .NotNull()
                .NotEmpty()
                .Must(d => d > DateTime.UtcNow);

            RuleFor(cmd => cmd.CreatedBy)
                .NotNull()
                .NotEmpty();
        }
    }
}
