using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.User
{
    public record GetUserResponce
    {
        public Guid Id { get; init; }
        public string FullName { get; init; } = "";
        public string Email { get; init; } = "";
        public RoleEnum Role { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
