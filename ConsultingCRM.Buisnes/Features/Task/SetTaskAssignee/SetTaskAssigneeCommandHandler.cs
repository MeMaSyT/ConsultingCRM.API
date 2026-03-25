using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Task.SetTaskAssignee
{
    public class SetTaskAssigneeCommandHandler : IRequestHandler<SetTaskAssigneeCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly ITasksRepository _tasksRepository;

        public SetTaskAssigneeCommandHandler(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }
        public async Task<MbResult<Guid, BuisnesException>> Handle(SetTaskAssigneeCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            var dbRequest = await _tasksRepository.SetTaskAssignee(request.Id, request.AssigneeId);

            if (!dbRequest.IsSuccess) result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(dbRequest.Error!));
            else result = MbResult<Guid, BuisnesException>.Success(dbRequest.Result);

            return result;
        }
    }
}
