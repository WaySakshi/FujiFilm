using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FujiFilmData.Context;
using FujiFilmData.EntityModel;
using Microsoft.EntityFrameworkCore;

namespace FujiFilmData.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.FF_User
                .Where(x => x.IsDeleted == null)
                .ToListAsync();
        }

       
        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.FF_User.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == null);
        }

        public async Task AddAsync(User entity)
        {
            await _context.FF_User.AddAsync(entity);
        }

        public void Update(User entity)
        {
            _context.FF_User.Update(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
