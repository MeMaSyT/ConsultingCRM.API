using FluentValidation;

namespace ConsultingCRM.Buisnes.Features.Task.ChangeTaskStatus
{
    public class ChangeTaskStatusValidator : AbstractValidator<ChangeTaskStatusCommand>
    {
        public ChangeTaskStatusValidator()
        {
            RuleFor(x => x)
                .Must(r =>
                    r.Status != Core.Enums.TaskStatusEnum.Blocked ||
                    (r.BlockReason != null && r.BlockReason.Replace(" ", "").Length > 0));
        }
    }
}
