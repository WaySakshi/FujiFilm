using FujiFilmData.Context;
using FujiFilmModel.Login;
using Microsoft.EntityFrameworkCore;

namespace FujiFilmData.LoginRepository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly ApplicationDbContext _context;

        public LoginRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ValidateUserAsync(LoginViewModel model)
        {
            var user = await _context.FF_User
                .FirstOrDefaultAsync(u =>
                    u.UserName == model.UserName &&
                    u.Password == model.Password &&
                    u.IsActive);

            return user != null;
        }
    }
}
