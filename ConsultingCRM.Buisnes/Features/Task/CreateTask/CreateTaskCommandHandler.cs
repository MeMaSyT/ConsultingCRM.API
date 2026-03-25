using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.CreateTask
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly ITasksRepository _tasksRepository;

        public CreateTaskCommandHandler(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }
        public async Task<MbResult<Guid, BuisnesException>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            var dto = new DtoCreateTask(
                Id: Guid.NewGuid(),
                Title: request.Title,
                Description: request.Description,
                Priority: request.Priority,
                Status: Core.Enums.TaskStatusEnum.New,
                CreatedAt: DateTime.UtcNow,
                Deadline: request.Deadline,
                BlockReason: "",
                AssigneeId: request.AssigneeId,
                CreatorId: request.CreatorId,
                ProjectId: request.ProjectId);
            ;
            var dbResponce = await _tasksRepository.CreateTask(dto);

            if (!dbResponce.IsSuccess) result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
            else result = MbResult<Guid, BuisnesException>.Success(dbResponce.Result);

            return result;
        }
    }
}
