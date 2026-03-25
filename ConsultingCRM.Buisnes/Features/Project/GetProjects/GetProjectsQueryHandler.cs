using AutoMapper;
using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.GetProjects
{
    public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, MbResult<List<GetProjectResponce>, BuisnesException>>
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly IMapper _mapper;

        public GetProjectsQueryHandler(IProjectsRepository projectsRepository, IMapper mapper)
        {
            _projectsRepository = projectsRepository;
            _mapper = mapper;
        }
        public async Task<MbResult<List<GetProjectResponce>, BuisnesException>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
        {
            MbResult<List<GetProjectResponce>, BuisnesException> result;

            var dbResponce = await _projectsRepository.GetProjects();

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<List<GetProjectResponce>, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            var responce = dbResponce.Result!
                .Select(p => _mapper.Map<GetProjectResponce>(p))
                .ToList();
            result = MbResult<List<GetProjectResponce>, BuisnesException>.Success(responce);

            return result;
        }
    }
}
