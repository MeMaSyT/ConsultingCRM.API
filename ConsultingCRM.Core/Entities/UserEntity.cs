using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.Entities
{
    public class UserEntity
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public RoleEnum Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<ProjectEntity> Projects { get; set; } = [];
        public List<TaskEntity> AssigneeTasks { get; set; } = [];
        public List<TaskEntity> CreatedTasks { get; set; } = [];
    }
}
