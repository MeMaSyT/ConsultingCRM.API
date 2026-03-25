using ConsultingCRM.Core.Entities;

namespace ConsultingCRM.Infrastructure.Auth
{
    public interface IJwtTokenService
    {
        string GenerateToken(UserEntity user);
    }
}