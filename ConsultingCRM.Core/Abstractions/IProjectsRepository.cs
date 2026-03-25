using ConsultingCRM.Core.DTO.Project;
using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;

namespace ConsultingCRM.DataAccess.Repositories
{
    public interface IProjectsRepository
    {
        Task<MbResult<Guid, DbException>> ChangeProjectStatus(Guid projectId, ProjectStatusEnum status);
        Task<MbResult<Guid, DbException>> CreateProject(DtoCreateProject project);
        Task<MbResult<ProjectEntity, DbException>> GetProjectById(Guid id);
        Task<MbResult<List<ProjectEntity>, DbException>> GetProjects();
    }
}