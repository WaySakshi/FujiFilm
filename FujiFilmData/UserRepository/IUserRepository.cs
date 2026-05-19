using System.Collections.Generic;
using System.Threading.Tasks;
using FujiFilmData.EntityModel;

namespace FujiFilmData.UserRepository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task AddAsync(User entity);
        void Update(User entity);
        Task<int> SaveChangesAsync();
    }
}
