using FujiFilmData.Context;
using FujiFilmData.EntityModel;
using Microsoft.EntityFrameworkCore;

namespace FujiFilmData.RoleRepository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllAsync()
        {
            return await _context.FF_Role.ToListAsync();
        }

        public async Task<Role> GetByIdAsync(int id)
        {
            return await _context.FF_Role.FindAsync(id);
        }

        public async Task AddAsync(Role role)
        {
            await _context.FF_Role.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Role role)
        {
            _context.FF_Role.Update(role);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _context.FF_Role.FindAsync(id);
            if (role != null)
            {
                _context.FF_Role.Remove(role);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(string roleName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return false;

            roleName = roleName.Trim().ToLower();

            return await _context.FF_Role
                .AnyAsync(r => r.RoleName != null &&
                               r.RoleName.ToLower() == roleName &&
                               r.Id != idToExclude);
        }
    }
}
