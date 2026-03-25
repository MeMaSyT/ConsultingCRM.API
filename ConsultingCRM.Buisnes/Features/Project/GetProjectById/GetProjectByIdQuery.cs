using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.GetProjectById
{
    public record GetProjectByIdQuery (Guid Id) : IRequest<MbResult<GetProjectResponce, BuisnesException>>;
}
