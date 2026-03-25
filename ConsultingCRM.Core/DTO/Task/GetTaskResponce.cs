using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Task
{
    public record GetTaskResponce
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = "";
        public string Description { get; init; } = "";
        public TaskPriorityEnum Priority { get; init; }
        public TaskStatusEnum Status { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime Deadline { get; init; }
        public string BlockReason { get; init; } = "";

        public Guid? AssigneeId { get; init; }
        public Guid CreatorId { get; init; }
        public Guid ProjectId { get; init; }
    }
}
