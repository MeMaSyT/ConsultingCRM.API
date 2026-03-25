using ConsultingCRM.Core.DTO.Auth;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using ConsultingCRM.Infrastructure.Auth;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.Auth.LoginUser
{
    internal class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, MbResult<LoginResponce, BuisnesException>>
    {
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IUsersRepository _usersRepository;

        public LoginUserCommandHandler(IJwtTokenService jwtTokenService, IUsersRepository usersRepository)
        {
            _jwtTokenService = jwtTokenService;
            _usersRepository = usersRepository;
        }

        public async Task<MbResult<LoginResponce, BuisnesException>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            MbResult<LoginResponce, BuisnesException> result;

            var userEntity = await _usersRepository.GetUserByEmail(request.Email.ToLower());

            if (!userEntity.IsSuccess)
            {
                result = MbResult<LoginResponce, BuisnesException>.Failure(new BuisnesException(userEntity.Error!));
                return result;
            }

            if (userEntity.Result!.Password != request.Password) {
                result = MbResult<LoginResponce, BuisnesException>.Failure(new BuisnesException(401, "Invalid password"));
                return result;
            }

            var token = _jwtTokenService.GenerateToken(userEntity.Result);

            result = MbResult<LoginResponce, BuisnesException>.Success(new LoginResponce(userEntity.Result.Id, token, userEntity.Result.Role));
            return result;
        }
    }
}
