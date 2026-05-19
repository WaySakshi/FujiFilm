using FujiFilmModel.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FujiFilmData.LoginRepository
{
    public interface ILoginRepository
    {
        Task<bool> ValidateUserAsync(LoginViewModel model);
    }
}
