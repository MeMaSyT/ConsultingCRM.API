using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;

namespace ConsultingCRM.DataAccess.Repositories
{
    public interface ITasksRepository
    {
        Task<MbResult<Guid, DbException>> ChangeTaskStatus(Guid taskId, TaskStatusEnum status, string? blockReason = null);
        Task<MbResult<Guid, DbException>> CreateTask(DtoCreateTask task);
        Task<MbResult<Guid, DbException>> EditTask(DtoEditTask editedTask);
        Task<MbResult<TaskEntity, DbException>> GetTaskById(Guid id);
        Task<MbResult<List<TaskEntity>, DbException>> GetTasksWithFilter(DtoTasksFilter? filter);
        Task<MbResult<Guid, DbException>> SetTaskAssignee(Guid taskId, Guid assigneeId);
        Task<MbResult<bool, DbException>> CheckIncompletedTasksInProject(Guid projectId);
        Task<MbResult<List<Guid>, DbException>> FindAndFixUncheckedOverdueTasks();
    }
}