using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.User
{
    public record CreateUserRequest
        (
        string FullName,
        string Email,
        string Password,
        RoleEnum Role
        );
}
