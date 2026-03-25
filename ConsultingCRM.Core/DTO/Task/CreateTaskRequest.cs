using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Task
{
    public record CreateTaskRequest(
        string Title,
        string Description,
        TaskPriorityEnum Priority,
        DateTime Deadline,
        Guid? AssigneeId,
        Guid CreatorId,
        Guid ProjectId
        );
}
