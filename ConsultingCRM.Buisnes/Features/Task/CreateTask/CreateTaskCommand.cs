using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.CreateTask
{
    public record CreateTaskCommand(
        string Title,
        string Description,
        TaskPriorityEnum Priority,
        DateTime Deadline,
        Guid? AssigneeId,
        Guid CreatorId,
        Guid ProjectId
        ) : IRequest<MbResult<Guid, BuisnesException>>;
}
