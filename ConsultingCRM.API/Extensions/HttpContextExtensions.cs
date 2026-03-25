using ConsultingCRM.Core.Enums;
using System.Security.Claims;

namespace ConsultingCRM.API.Extensions
{
    public static class HttpContextExtensions
    {
        public static Guid GetUserId(this HttpContext context)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
        }

        public static RoleEnum GetUserRole(this HttpContext context)
        {
            var strRole = context.User.FindFirst(ClaimTypes.Role)?.Value;
            return (RoleEnum) Enum.Parse(typeof(RoleEnum), strRole!);
        }
    }
}
