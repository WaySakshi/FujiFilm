using FujiFilmBusiness.LoginServices;
using FujiFilmBusiness.RoleService;
using FujiFilmBusiness.UserService;
using FujiFilmData.UserRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using FujiFilmData.EntityModel;
using FujiFilmData.LoginRepository;
using FujiFilmData.RoleRepository;
using FujiFilmBusiness.EncryptService;
using FujiFilmData.EncryptRepository;

namespace FujiFilmUtility.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            // User services
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            // Role services
            services.AddScoped<IRoleService, RoleService>();

            // Login services
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IEncryptService, EncryptService>();
            services.AddScoped<IEncryptRepository, EncryptRepository>();

            return services;
        }
    }
}
