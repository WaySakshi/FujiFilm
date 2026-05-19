using FujiFilmModel.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FujiFilmBusiness.LoginServices
{
    public interface ILoginService
    {
        Task<bool> LoginAsync(LoginViewModel loginModel);
    }
}
