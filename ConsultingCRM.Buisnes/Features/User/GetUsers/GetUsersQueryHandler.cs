using AutoMapper;
using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.User.GetUsers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, MbResult<List<GetUserResponce>, BuisnesException>>
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IMapper _mapper;

        public GetUsersQueryHandler(IUsersRepository usersRepository, IMapper mapper)
        {
            _usersRepository = usersRepository;
            _mapper = mapper;
        }
        public async Task<MbResult<List<GetUserResponce>, BuisnesException>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            MbResult<List<GetUserResponce>, BuisnesException> result;

            var dbResponce = await _usersRepository.GetUsers();

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<List<GetUserResponce>, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            var responce = dbResponce.Result!
                .Select(p => _mapper.Map<GetUserResponce>(p))
                .ToList();
            result = MbResult<List<GetUserResponce>, BuisnesException>.Success(responce);

            return result;
        }
    }
}
