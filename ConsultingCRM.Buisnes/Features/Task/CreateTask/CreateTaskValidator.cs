using FluentValidation;

namespace ConsultingCRM.Buisnes.Features.Task.CreateTask
{
    public class CreateTaskValidator : AbstractValidator<CreateTaskCommand>
    {
        public CreateTaskValidator()
        {
            RuleFor(cmd => cmd.Title)
                .NotNull()
                .NotEmpty()
                .MinimumLength(3)
                .Must(name => name.Replace(" ", "").Length > 0);

            RuleFor(cmd => cmd.Description)
                .MaximumLength(5000)
                .Must(name => name == null || name != null && name.Replace(" ", "").Length > 0)
                .WithMessage("Description is space symbol");

            RuleFor(cmd => cmd.Priority)
                .NotNull();

            RuleFor(cmd => cmd.Deadline)
                .NotNull()
                .NotEmpty()
                .Must(d => d > DateTime.UtcNow);

            RuleFor(cmd => cmd.AssigneeId);

            RuleFor(cmd => cmd.CreatorId)
                .NotNull()
                .NotEmpty();

            RuleFor(cmd => cmd.ProjectId)
                .NotNull()
                .NotEmpty();
        }
    }
}
