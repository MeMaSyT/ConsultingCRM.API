using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.SetTaskAssignee
{
    public record SetTaskAssigneeCommand (
        Guid Id,
        Guid AssigneeId
        ) : IRequest<MbResult<Guid, BuisnesException>>;
}
