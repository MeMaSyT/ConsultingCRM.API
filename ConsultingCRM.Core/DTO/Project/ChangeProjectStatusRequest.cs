using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Project
{
    public record ChangeProjectStatusRequest(
        ProjectStatusEnum Status
        );
}
