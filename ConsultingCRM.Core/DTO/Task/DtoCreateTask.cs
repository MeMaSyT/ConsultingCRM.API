using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Task
{
    public record DtoCreateTask
        (
        Guid Id,
        string Title,
        string Description,
        TaskPriorityEnum Priority,
        TaskStatusEnum Status,
        DateTime CreatedAt,
        DateTime Deadline,
        string BlockReason,

        Guid? AssigneeId,
        Guid CreatorId,
        Guid ProjectId
        );
    
}
