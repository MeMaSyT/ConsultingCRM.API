using AutoMapper;
using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.GetProjectById
{
    public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, MbResult<GetProjectResponce, BuisnesException>>
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly IMapper _mapper;

        public GetProjectByIdQueryHandler(IProjectsRepository projectsRepository, IMapper mapper)
        {
            _projectsRepository = projectsRepository;
            _mapper = mapper;
        }
        public async Task<MbResult<GetProjectResponce, BuisnesException>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
        {
            MbResult<GetProjectResponce, BuisnesException> result;

            var dbResponce = await _projectsRepository.GetProjectById(request.Id);

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<GetProjectResponce, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            var responce = _mapper.Map<GetProjectResponce>(dbResponce.Result);
            result = MbResult<GetProjectResponce, BuisnesException>.Success(responce);

            return result;
        }
    }
}
