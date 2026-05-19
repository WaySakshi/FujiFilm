using AutoMapper;
using FujiFilmBusiness.UserService;
using FujiFilmModel.UserModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;

namespace FujiFilm.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UserController(IUserService userService, IMapper mapper)
        {
            _mapper = mapper;
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<ActionResult> GetUserList([DataSourceRequest] DataSourceRequest request)
        {
            var users = await _userService.GetAllAsync();
            //var usersList = _mapper.Map<List<UserListViewModel>>(users);
            DataSourceResult result = users.ToDataSourceResult(request, p => new UserListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                UserName = p.UserName,
                Email = p.Email,
                PhoneNumber = p.PhoneNumber,
                IsActive = p.IsActive,
            });

            return Json(result);
        }

        // ✅ This will now fetch data from usp_GetAllUsers
        //public async Task<ActionResult> GetUserList([DataSourceRequest] DataSourceRequest request)
        //{
        //    var users = await _userService.GetAllAsync();
        //    DataSourceResult result = users.ToDataSourceResult(request);
        //    return Json(result);
        //}
        public async Task<IActionResult> _AddOrEdit(int id = 0)
        {
            if (id == 0)
                return PartialView("_AddOrEdit", new UserViewModel());

            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return PartialView("_AddOrEdit", user); 
        }

        [HttpPost]
        public async Task<IActionResult> _AddOrEdit(UserViewModel user)
        {
            if (user.Id == 0)
            {
                // Create new user
                var result = await _userService.CreateAsync(user);
                if (result > 0)
                    return Json(new { success = true });
            }
            else
            {
                // Update existing user
                var existing = await _userService.GetByIdAsync(user.Id);
                if (existing == null)
                    return NotFound();

                var result = await _userService.UpdateAsync(user);
                if (result > 0)
                    return Json(new { success = true });
            }

            // If something fails
            return Json(new { success = false, message = "Something went wrong." });
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _userService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}
