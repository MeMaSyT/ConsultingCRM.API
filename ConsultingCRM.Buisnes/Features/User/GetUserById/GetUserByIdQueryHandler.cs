using AutoMapper;
using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.User.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, MbResult<GetUserResponce, BuisnesException>>
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IMapper _mapper;

        public GetUserByIdQueryHandler(IUsersRepository usersRepository, IMapper mapper)
        {
            _usersRepository = usersRepository;
            _mapper = mapper;
        }
        public async Task<MbResult<GetUserResponce, BuisnesException>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            MbResult<GetUserResponce, BuisnesException> result;

            var dbResponce = await _usersRepository.GetUserById(request.Id);

            if (!dbResponce.IsSuccess)
            {
                result = MbResult<GetUserResponce, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
                return result;
            }

            var responce = _mapper.Map<GetUserResponce>(dbResponce.Result);
            result = MbResult<GetUserResponce, BuisnesException>.Success(responce);

            return result;
        }
    }
}
