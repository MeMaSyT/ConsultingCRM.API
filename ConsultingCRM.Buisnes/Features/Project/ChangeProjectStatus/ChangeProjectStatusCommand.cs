using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.ChangeProjectStatus
{
    public record ChangeProjectStatusCommand(
        Guid Id, 
        ProjectStatusEnum Status,
        RoleEnum UserRole
        ) : IRequest<MbResult<Guid, BuisnesException>>;
}
