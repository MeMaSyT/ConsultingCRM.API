using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.ChangeTaskStatus
{
    public record ChangeTaskStatusCommand (
        Guid Id,
        TaskStatusEnum Status,
        string? BlockReason,
        RoleEnum UserRole,
        Guid UserId
        ) : IRequest<MbResult<Guid, BuisnesException>>;
}
