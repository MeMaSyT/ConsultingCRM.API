using AutoMapper;
using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.GetTasks
{
    public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, MbResult<List<GetTaskResponce>, BuisnesException>>
    {
        private readonly ITasksRepository _tasksRepository;
        private readonly IMapper _mapper;

        public GetTasksQueryHandler(ITasksRepository tasksRepository, IMapper mapper)
        {
            _tasksRepository = tasksRepository;
            _mapper = mapper;
        }
        public async Task<MbResult<List<GetTaskResponce>, BuisnesException>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
        {
            MbResult<List<GetTaskResponce>, BuisnesException> result;

            var dbResponce = await _tasksRepository.GetTasksWithFilter(request.filter);

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<List<GetTaskResponce>, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            var responce = dbResponce.Result!
                .Select(t => _mapper.Map<GetTaskResponce>(t))
                .ToList();
            result = MbResult<List<GetTaskResponce>, BuisnesException>.Success(responce);

            return result;
        }
    }
}
