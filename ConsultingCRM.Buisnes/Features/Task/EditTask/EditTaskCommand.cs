using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.EditTask
{
    public record EditTaskCommand (
        Guid Id,
        string Title,
        string Description,
        TaskPriorityEnum Priority,
        DateTime Deadline,
        Guid? AssigneeId
        ) : IRequest<MbResult<Guid, BuisnesException>>;
}
