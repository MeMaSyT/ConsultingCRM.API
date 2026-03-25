using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Task
{
    public class DtoTasksFilter
    {
        public TaskStatusEnum? Status { get; set; } = null;
        public TaskPriorityEnum? Priority { get; set; } = null;
        public Guid? AssigneeId { get; set; } = null;
        public Guid? ProjectId { get; set; } = null;
        public bool isOverdue { get; set; } = false;
    }
    
}
