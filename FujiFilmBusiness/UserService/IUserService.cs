using FujiFilmData.EntityModel;
using FujiFilmModel.UserModel;

namespace FujiFilmBusiness.UserService
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<UserViewModel> GetByIdAsync(int id);
        Task<int> CreateAsync(UserViewModel model);
        Task<int> UpdateAsync(UserViewModel model);
        Task<int> DeleteAsync(int id);
    }
}
