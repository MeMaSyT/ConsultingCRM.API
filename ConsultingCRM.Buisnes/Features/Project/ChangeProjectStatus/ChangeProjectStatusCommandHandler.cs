using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Project.ChangeProjectStatus
{
    public class ChangeProjectStatusCommandHandler : IRequestHandler<ChangeProjectStatusCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITasksRepository _tasksRepository;

        public ChangeProjectStatusCommandHandler(IProjectsRepository projectsRepository, ITasksRepository tasksRepository)
        {
            _projectsRepository = projectsRepository;
            _tasksRepository = tasksRepository;
        }
        public async Task<MbResult<Guid, BuisnesException>> Handle(ChangeProjectStatusCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            //Buisnes logic limits only for non admin users
            if (request.UserRole != RoleEnum.Admin) {
                if (request.Status == ProjectStatusEnum.Completed)
                {
                    var hasIncompletedTasksResponce = await _tasksRepository.CheckIncompletedTasksInProject(request.Id);
                    bool hasIncompletedTasks = hasIncompletedTasksResponce.Result;

                    if (hasIncompletedTasks)
                    {
                        result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(409, "Project has incomplete tasks"));
                        return result;
                    }
                }
            }

            var dbResponce = await _projectsRepository.ChangeProjectStatus(request.Id, request.Status);

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            result = MbResult<Guid, BuisnesException>.Success(dbResponce.Result);

            return result;
        }
    }
}
