using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.Entities
{
    public class TaskEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public TaskPriorityEnum Priority { get; set; }
        public TaskStatusEnum Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime Deadline { get; set; }
        public string BlockReason { get; set; } = "";
        
        public Guid? AssigneeId { get; set; }
        public Guid CreatorId { get; set; }
        public Guid ProjectId { get; set; }

        public UserEntity? Assignee { get; set; }
        public UserEntity? Creator { get; set; }
        public ProjectEntity? Project { get; set; }
    }
}
