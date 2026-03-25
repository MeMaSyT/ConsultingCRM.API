namespace ConsultingCRM.Core.DTO.Auth
{
    public record LoginRequest
        (
        string Email,
        string Password
        );
}
