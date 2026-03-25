using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Results;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.User.GetUsers
{
    public class GetUsersQuery() : IRequest<MbResult<List<GetUserResponce>, BuisnesException>>;
}
