using ConsultingCRM.Core.DTO.Task;
using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace ConsultingCRM.DataAccess.Repositories
{
    public class TasksRepository : ITasksRepository
    {
        private readonly ConsultingCrmDbContext _context;

        public TasksRepository(ConsultingCrmDbContext context)
        {
            _context = context;
        }

        public async Task<MbResult<Guid, DbException>> CreateTask(DtoCreateTask task)
        {
            MbResult<Guid, DbException> result;

            var newEntity = new TaskEntity
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                Deadline = task.Deadline,
                BlockReason = task.BlockReason,

                AssigneeId = task.AssigneeId,
                CreatorId = task.CreatorId,
                ProjectId = task.ProjectId,
            };

            await _context.Tasks.AddAsync(newEntity);

            int affectedRows = await _context.SaveChangesAsync();

            if (affectedRows > 0) result = MbResult<Guid, DbException>.Success(newEntity.Id);
            else result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_CREATE_ERROR);

            return result;
        }
        public async Task<MbResult<Guid, DbException>> EditTask(DtoEditTask editedTask)
        {
            MbResult<Guid, DbException> result;

            var entity = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == editedTask.Id);

            if (entity == null)
            {
                result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
                return result;
            }

            entity.Title = editedTask.Title ?? entity.Title;
            entity.Description = editedTask.Description ?? entity.Description;
            entity.Priority = editedTask.Priority ?? entity.Priority;
            entity.Deadline = editedTask.Deadline ?? entity.Deadline;
            entity.AssigneeId = editedTask.AssigneeId ?? entity.AssigneeId;

            await _context.SaveChangesAsync();

            result = MbResult<Guid, DbException>.Success(entity.Id);
            return result;
        }
        public async Task<MbResult<TaskEntity, DbException>> GetTaskById(Guid id)
        {
            MbResult<TaskEntity, DbException> result;

            var entity = await _context.Tasks
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (entity == null) result = MbResult<TaskEntity, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<TaskEntity, DbException>.Success(entity);

            return result;
        }
        public async Task<MbResult<List<TaskEntity>, DbException>> GetTasks()
        {
            MbResult<List<TaskEntity>, DbException> result;

            var entities = await _context.Tasks
                .AsNoTracking()
                .ToListAsync();

            if (entities == null) result = MbResult<List<TaskEntity>, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<List<TaskEntity>, DbException>.Success(entities);

            return result;
        }
        public async Task<MbResult<List<TaskEntity>, DbException>> GetTasksWithFilter(DtoTasksFilter? filter)
        {
            MbResult<List<TaskEntity>, DbException> result;

            var entities = await _context.Tasks
                .AsNoTracking()
                .Where(t =>
                (filter == null) ||
                (filter.Status == null || t.Status == filter.Status) &&
                (filter.Priority == null || t.Priority == filter.Priority) &&
                (filter.AssigneeId == null || t.AssigneeId == filter.AssigneeId) &&
                (filter.ProjectId == null || t.ProjectId == filter.ProjectId) &&
                (!filter.isOverdue || t.Status == TaskStatusEnum.Overdue))
                .ToListAsync();

            if (entities == null) result = MbResult<List<TaskEntity>, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<List<TaskEntity>, DbException>.Success(entities);

            return result;
        }
        public async Task<MbResult<Guid, DbException>> ChangeTaskStatus(Guid taskId, TaskStatusEnum status, string? blockReason = null)
        {
            MbResult<Guid, DbException> result;

            var entity = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (entity == null)
            {
                result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
                return result;
            }

            entity.Status = status;
            if (status == TaskStatusEnum.Blocked) entity.BlockReason = blockReason!;

            await _context.SaveChangesAsync();

            result = MbResult<Guid, DbException>.Success(entity.Id);
            return result;
        }
        public async Task<MbResult<Guid, DbException>> SetTaskAssignee(Guid taskId, Guid assigneeId)
        {
            MbResult<Guid, DbException> result;

            var entity = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (entity == null)
            {
                result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
                return result;
            }

            entity.AssigneeId = assigneeId;

            await _context.SaveChangesAsync();

            result = MbResult<Guid, DbException>.Success(entity.Id);
            return result;
        }
        public async Task<MbResult<bool, DbException>> CheckIncompletedTasksInProject(Guid projectId) //has incompletedTasks ? true : false
        {
            MbResult<bool, DbException> result;

            var incompletedTasks = await _context.Tasks
                .AsNoTracking()
                .Where(t => t.ProjectId == projectId)
                .Where(t => t.Status == TaskStatusEnum.New || t.Status == TaskStatusEnum.InProgress)
                .ToListAsync();

            if (incompletedTasks == null || incompletedTasks.Count == 0) result = MbResult <bool, DbException>.Success(false);
            else result = MbResult<bool, DbException>.Success(true);

            return result;
        }
        public async Task<MbResult<List<Guid>, DbException>> FindAndFixUncheckedOverdueTasks()
        {
            MbResult<List<Guid>, DbException> result;

            var entities = await _context.Tasks
                .Where(t => t.Deadline < DateTime.UtcNow && 
                (t.Status == TaskStatusEnum.New || t.Status == TaskStatusEnum.InProgress))
                .ToListAsync();

            foreach (var entity in entities)
            {
                entity.Status = TaskStatusEnum.Overdue;
            }
            await _context.SaveChangesAsync();

            if (entities == null || entities.Count == 0) result = MbResult<List<Guid>, DbException>.Success([]);
            else result = MbResult<List<Guid>, DbException>.Success(entities.Select(t => t.Id).ToList());

            return result;
        }
    }
}
