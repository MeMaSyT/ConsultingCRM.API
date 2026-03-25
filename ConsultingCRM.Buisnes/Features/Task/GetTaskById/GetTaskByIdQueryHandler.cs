using AutoMapper;
using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.GetTaskById
{
    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, MbResult<GetTaskResponce, BuisnesException>>
    {
        private readonly ITasksRepository _tasksRepository;
        private readonly IMapper _mapper;

        public GetTaskByIdQueryHandler(ITasksRepository tasksRepository, IMapper mapper)
        {
            _tasksRepository = tasksRepository;
            _mapper = mapper;
        }

        public async Task<MbResult<GetTaskResponce, BuisnesException>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            MbResult<GetTaskResponce, BuisnesException> result;

            var dbResponce = await _tasksRepository.GetTaskById(request.Id);

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<GetTaskResponce, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            var dbResult = dbResponce.Result!;

            //Executor limits
            if (request.UserRole == Core.Enums.RoleEnum.Executor)
            {
                if (dbResult.AssigneeId != request.UserId)
                {
                    result = MbResult<GetTaskResponce, BuisnesException>.Failure(new BuisnesException(403, "Access Denied"));
                    return result;
                }
            }

            var responce = _mapper.Map<GetTaskResponce>(dbResult);
            result = MbResult<GetTaskResponce, BuisnesException>.Success(responce);

            return result;
        }
    }
}
