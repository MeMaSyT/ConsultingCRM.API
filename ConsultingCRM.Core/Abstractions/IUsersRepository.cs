using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Results;

namespace ConsultingCRM.DataAccess.Repositories
{
    public interface IUsersRepository
    {
        Task<MbResult<Guid, DbException>> CreateUser(DtoCreateUser user);
        Task<MbResult<UserEntity, DbException>> GetUserById(Guid id);
        Task<MbResult<List<UserEntity>, DbException>> GetUsers();
        Task<MbResult<UserEntity, DbException>> GetUserByEmail(string email);
    }
}