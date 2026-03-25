using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.ChangeTaskStatus
{
    public class ChangeTaskStatusCommandHandler : IRequestHandler<ChangeTaskStatusCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly ITasksRepository _tasksRepository;

        public ChangeTaskStatusCommandHandler(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }
        public async Task<MbResult<Guid, BuisnesException>> Handle(ChangeTaskStatusCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            var task = await _tasksRepository.GetTaskById(request.Id);

            if (!task.IsSuccess)
            {
                result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(task.Error!));
                return result;
            }

            //Executor limits
            if (request.UserRole == RoleEnum.Executor)
            {
                if (task.Result!.AssigneeId != request.UserId)
                {
                    result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(403, "Access Denied"));
                    return result;
                }
            }

            //Buisnes logic limits only for non admin users
            if (request.UserRole != RoleEnum.Admin) {
                if (task.Result!.Status == TaskStatusEnum.Cancelled)
                {
                    result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(409, "Task Already Cancelled"));
                    return result;
                }

                if (task.Result!.Status == TaskStatusEnum.Done)
                {
                    result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(409, "Task Already Done"));
                    return result;
                }
            }

            var dbResponce = await _tasksRepository.ChangeTaskStatus(request.Id, request.Status, request.BlockReason);

            result = MbResult<Guid, BuisnesException>.Success(dbResponce.Result);

            return result;
        }
    }
}
