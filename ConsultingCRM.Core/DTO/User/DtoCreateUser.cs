using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.User
{
    public record DtoCreateUser
        (
        Guid Id,
        string FullName,
        string Email,
        string Password,
        RoleEnum Role,
        DateTime CreatedAt
        );
}
