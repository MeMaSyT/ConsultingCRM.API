using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Task
{
    public record EditTaskRequest(
        string Title,
        string Description,
        TaskPriorityEnum Priority,
        DateTime Deadline,
        Guid? AssigneeId
        );
}
