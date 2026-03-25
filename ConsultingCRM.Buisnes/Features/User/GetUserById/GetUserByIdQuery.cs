using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.User.GetUserById
{
    public record GetUserByIdQuery (Guid Id) : IRequest<MbResult<GetUserResponce, BuisnesException>>;
}
