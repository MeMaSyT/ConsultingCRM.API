using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Project
{
    public record DtoCreateProject
        (
        Guid Id,
        string Name,
        string Description,
        string ClientName,
        DateTime CreatedAt,
        DateTime Deadline,
        ProjectStatusEnum Status,

        Guid CreatedBy
        );
}
