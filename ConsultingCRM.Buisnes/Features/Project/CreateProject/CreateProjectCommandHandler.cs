using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.CreateProject
{
    public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly IProjectsRepository _projectsRepository;

        public CreateProjectCommandHandler(IProjectsRepository projectsRepository)
        {
            _projectsRepository = projectsRepository;
        }

        public async Task<MbResult<Guid, BuisnesException>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            var dto = new DtoCreateProject(
                Id: Guid.NewGuid(),
                Name: request.Name,
                Description: request.Description,
                ClientName: request.ClientName,
                CreatedAt: DateTime.UtcNow,
                Deadline: request.Deadline,
                Status: Core.Enums.ProjectStatusEnum.Draft,
                CreatedBy: request.CreatedBy);
            ;
            var dbResponce = await _projectsRepository.CreateProject(dto);

            if (!dbResponce.IsSuccess) result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
            else result = MbResult<Guid, BuisnesException>.Success(dbResponce.Result);

            return result;
        }
    }
}
