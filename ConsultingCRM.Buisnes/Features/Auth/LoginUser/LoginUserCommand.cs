using ConsultingCRM.Core.DTO.Auth;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Auth.LoginUser
{
    public record LoginUserCommand(
        string Email,
        string Password
        ) : IRequest<MbResult<LoginResponce, BuisnesException>>;
    
}
