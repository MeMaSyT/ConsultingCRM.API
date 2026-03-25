using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Results;
using ConsultingCRM.DataAccess.Repositories;
using MediatR;

namespace ConsultingCRM.Buisnes.Features.User.CreateUser
{
    internal class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, MbResult<Guid, BuisnesException>>
    {
        private readonly IUsersRepository _usersRepository;

        public CreateUserCommandHandler(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }
        public async Task<MbResult<Guid, BuisnesException>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            MbResult<Guid, BuisnesException> result;

            var dto = new DtoCreateUser(
                Id: Guid.NewGuid(),
                FullName: request.FullName,
                Email: request.Email.ToLower(),
                Password: request.Password,
                Role: request.Role,
                CreatedAt: DateTime.UtcNow);
            ;
            var dbResponce = await _usersRepository.CreateUser(dto);

            if (!dbResponce.IsSuccess) result = MbResult<Guid, BuisnesException>.Failure(new BuisnesException(dbResponce.Error!));
            else result = MbResult<Guid, BuisnesException>.Success(dbResponce.Result);

            return result;
        }
    }
}
