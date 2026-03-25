using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace ConsultingCRM.DataAccess.Repositories
{
    public class ProjectsRepository : IProjectsRepository
    {
        private readonly ConsultingCrmDbContext _context;

        public ProjectsRepository(ConsultingCrmDbContext context)
        {
            _context = context;
        }

        public async Task<MbResult<Guid, DbException>> CreateProject(DtoCreateProject project)
        {
            MbResult<Guid, DbException> result;

            var newEntity = new ProjectEntity
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                ClientName = project.ClientName,
                CreatedAt = project.CreatedAt,
                Deadline = project.Deadline,
                Status = project.Status,

                CreatedBy = project.CreatedBy,
            };

            await _context.Projects.AddAsync(newEntity);

            int affectedRows = await _context.SaveChangesAsync();

            if (affectedRows > 0) result = MbResult<Guid, DbException>.Success(newEntity.Id);
            else result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_CREATE_ERROR);

            return result;
        }
        public async Task<MbResult<List<ProjectEntity>, DbException>> GetProjects()
        {
            MbResult<List<ProjectEntity>, DbException> result;

            var entities = await _context.Projects
                .AsNoTracking()
                .ToListAsync();

            if (entities == null) result = MbResult<List<ProjectEntity>, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<List<ProjectEntity>, DbException>.Success(entities);

            return result;
        }
        public async Task<MbResult<ProjectEntity, DbException>> GetProjectById(Guid id)
        {
            MbResult<ProjectEntity, DbException> result;

            var entity = await _context.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (entity == null) result = MbResult<ProjectEntity, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<ProjectEntity, DbException>.Success(entity);

            return result;
        }
        public async Task<MbResult<Guid, DbException>> ChangeProjectStatus(Guid projectId, ProjectStatusEnum status)
        {
            MbResult<Guid, DbException> result;

            var entity = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (entity == null)
            {
                result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
                return result;
            }

            entity.Status = status;
            await _context.SaveChangesAsync();

            result = MbResult<Guid, DbException>.Success(entity.Id);

            return result;
        }
    }
}
