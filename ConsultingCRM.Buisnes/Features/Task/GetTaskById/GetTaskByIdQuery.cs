using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.GetTaskById
{
    public record GetTaskByIdQuery(
        Guid Id, 
        RoleEnum UserRole, 
        Guid UserId) : IRequest<MbResult<GetTaskResponce, BuisnesException>>;
}
