using FujiFilmData.Context;
using FujiFilmData.EntityModel;
using FujiFilmData.RoleRepository;


namespace FujiFilmBusiness.RoleService
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        public async Task<List<Role>> GetAllAsync()
        {
            return await _roleRepository.GetAllAsync();
        }
        public async Task<Role> GetByIdAsync(int id)
        {
            return await _roleRepository.GetByIdAsync(id);
        }
        public async Task AddAsync(Role role)
        {
            await _roleRepository.AddAsync(role);
        }
        public async Task UpdateAsync(Role role)
        {
            await _roleRepository.UpdateAsync(role);
        }
        public async Task DeleteAsync(int id)
        {
            await _roleRepository.DeleteAsync(id);
        }
        public async Task<bool> ExistsAsync(string roleName, int id)
        {
            return await _roleRepository.ExistsAsync(roleName, id);
        }
    }
}
