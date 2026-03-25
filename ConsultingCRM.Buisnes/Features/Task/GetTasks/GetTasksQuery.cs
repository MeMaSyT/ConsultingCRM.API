using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.GetTasks
{
    public record GetTasksQuery (DtoTasksFilter? filter = null) : IRequest<MbResult<List<GetTaskResponce>, BuisnesException>>;
}
