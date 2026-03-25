using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.Entities
{
    public class ProjectEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string ClientName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime Deadline { get; set; }
        public ProjectStatusEnum Status { get; set; }
        public Guid CreatedBy { get; set; }

        public UserEntity? User { get; set; }
        public List<TaskEntity> Tasks { get; set; } = [];
    }
}
