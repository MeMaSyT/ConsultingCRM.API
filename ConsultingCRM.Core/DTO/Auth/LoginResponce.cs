using ConsultingCRM.Core.Enums;

namespace ConsultingCRM.Core.DTO.Auth
{
    public record LoginResponce
        (
        Guid userId,
        string Token,
        RoleEnum Role
        );
}
