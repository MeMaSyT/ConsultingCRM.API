using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.GetProjects
{
    public record GetProjectsQuery() : IRequest<MbResult<List<GetProjectResponce>, BuisnesException>>;
}
