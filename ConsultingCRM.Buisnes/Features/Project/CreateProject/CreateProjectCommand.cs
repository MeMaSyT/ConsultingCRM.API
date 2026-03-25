using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.CreateProject
{
    public record CreateProjectCommand(
        string Name,
        string Description,
        string ClientName,
        DateTime Deadline,
        Guid CreatedBy) : IRequest<MbResult<Guid, BuisnesException>>;
}       
        

        