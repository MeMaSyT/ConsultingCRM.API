using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Task
{
    public record ChangeTaskStatusRequest(
        TaskStatusEnum Status,
        string? BlockReason = null
        );
}
