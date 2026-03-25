using ConsultingCRM.Core.DTO.User;
using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace ConsultingCRM.DataAccess.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly ConsultingCrmDbContext _context;

        public UsersRepository(ConsultingCrmDbContext context)
        {
            _context = context;
        }

        public async Task<MbResult<Guid, DbException>> CreateUser(DtoCreateUser user)
        {
            MbResult<Guid, DbException> result;

            var newEntity = new UserEntity
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Password = user.Password,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
            };

            await _context.Users.AddAsync(newEntity);

            int affectedRows = await _context.SaveChangesAsync();

            if (affectedRows > 0) result = MbResult<Guid, DbException>.Success(newEntity.Id);
            else result = MbResult<Guid, DbException>.Failure(DbException.ENTITY_CREATE_ERROR);

            return result;
        }
        public async Task<MbResult<List<UserEntity>, DbException>> GetUsers()
        {
            MbResult<List<UserEntity>, DbException> result;

            var entities = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            if (entities == null) result = MbResult<List<UserEntity>, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<List<UserEntity>, DbException>.Success(entities);

            return result;
        }
        public async Task<MbResult<UserEntity, DbException>> GetUserById(Guid id)
        {
            MbResult<UserEntity, DbException> result;

            var entity = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (entity == null) result = MbResult<UserEntity, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<UserEntity, DbException>.Success(entity);

            return result;
        }
        public async Task<MbResult<UserEntity, DbException>> GetUserByEmail(string email)
        {
            MbResult<UserEntity, DbException> result;

            var entity = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Email == email);

            if (entity == null) result = MbResult<UserEntity, DbException>.Failure(DbException.ENTITY_NOT_FOUND);
            else result = MbResult<UserEntity, DbException>.Success(entity);

            return result;
        }
    }
}
