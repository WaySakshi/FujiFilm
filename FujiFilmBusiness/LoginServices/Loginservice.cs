using FujiFilmData.Context;
using FujiFilmData.LoginRepository;
using FujiFilmModel.Login;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FujiFilmBusiness.LoginServices
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;

        public LoginService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }
        public async Task<bool> LoginAsync(LoginViewModel loginModel)
        {
            return await _loginRepository.ValidateUserAsync(loginModel);
        }
    }
}

