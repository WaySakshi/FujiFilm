using Dapper;
using FujiFilmData.EntityModel;
using FujiFilmData.UserRepository;
using FujiFilmModel.UserModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace FujiFilmBusiness.UserService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository repo, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
        //  GET USER BY ID
        public async Task<UserViewModel> GetByIdAsync(int id)
        {
            var u = await _repo.GetByIdAsync(id);
            if (u == null)
                throw new Exception("User not found");

            return new UserViewModel
            {
                Id = u.Id,
                Name = u.Name,
                PhoneNumber = u.PhoneNumber,
                Email = u.Email,
                UserName = u.UserName,
                IsActive = u.IsActive,
                WorkStation = u.WorkStation,
                RoleId = u.RoleId
            };
        }
        //  CREATE USER
        public async Task<int> CreateAsync(UserViewModel model)
        {
            var user = new User
            {
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                UserName = model.UserName,
                Password = model.Password,
                ConfirmPassword = model.ConfirmPassword,
                IsActive = model.IsActive,
                WorkStation = model.WorkStation,
                CreatedBy = model.CreatedBy,
                CreatedOn = DateTime.UtcNow,
                RoleId = model.RoleId
            };

            await _repo.AddAsync(user);
            return await _repo.SaveChangesAsync();
        }
        //  UPDATE USER
        public async Task<int> UpdateAsync(UserViewModel model)
        {
            var user = await _repo.GetByIdAsync(model.Id);
            if (user == null)
                throw new Exception("User not found");

            user.Name = model.Name;
            user.PhoneNumber = model.PhoneNumber;
            user.Email = model.Email;
            user.UserName = model.UserName;
            user.IsActive = model.IsActive;
            user.WorkStation = model.WorkStation;
            user.UpdatedBy = model.UpdatedBy ?? model.CreatedBy;
            user.UpdatedOn = DateTime.UtcNow;
            user.RoleId = model.RoleId;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                user.Password = _passwordHasher.HashPassword(user, model.Password);
                user.ConfirmPassword = user.Password;
            }

            _repo.Update(user);
            return await _repo.SaveChangesAsync();
        }
        // DELETE USER (Soft Delete)
        public async Task<int> DeleteAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");

            user.IsDeleted = DateTime.UtcNow;
            _repo.Update(user);
            return await _repo.SaveChangesAsync();
        }
    }
}
