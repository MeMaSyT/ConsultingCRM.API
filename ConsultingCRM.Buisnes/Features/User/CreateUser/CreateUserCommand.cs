using ConsultingCRM.Core.Enums;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.User.CreateUser
{
    public record CreateUserCommand(
        string FullName,
        string Email,
        string Password,
        RoleEnum Role
        ) : IRequest<MbResult<Guid, BuisnesException>>;
}
