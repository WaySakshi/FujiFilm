using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using FujiFilmBusiness.RoleService;
using FujiFilmModel.RoleModel;
using AutoMapper;
using FujiFilmData.EntityModel;

public class RoleController : Controller
{
    private readonly IRoleService _roleService;
    private readonly IMapper _mapper;

    public RoleController(IRoleService roleService, IMapper mapper)
    {
        _roleService = roleService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetRoles([DataSourceRequest] DataSourceRequest request)
    {
        var roles = await _roleService.GetAllAsync(); 
        var model = _mapper.Map<List<RoleViewModel>>(roles);

        var result = model.ToDataSourceResult(request);
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> AddOrEdit(int id)
    {
        RoleViewModel model;

        if (id == 0)
        {
            model = new RoleViewModel { IsActive = true };
        }
        else
        {
            var entity = await _roleService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<RoleViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(RoleViewModel model)
    {
        bool isDuplicate = await _roleService.ExistsAsync(model.RoleName, model.Id);
        if (isDuplicate)
        {
            //  for duplicate
            return Json(new { success = false, message = "This role already exists." });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Role>(model);
            await _roleService.AddAsync(entity);
            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _roleService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Role not found." });

            entity.RoleName = model.RoleName;
            entity.IsActive = model.IsActive;
            entity.UpdatedDate = DateTime.UtcNow;

            await _roleService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entity = await _roleService.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        await _roleService.DeleteAsync(id);
        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> GetRolesDropdown()
    {
        var roles = await _roleService.GetAllAsync();
        var activeRoles = roles
            .Where(r => r.IsActive)
            .Select(r => new
            {
                Value = r.Id,
                Text = r.RoleName
            })
            .ToList();

        return Json(activeRoles);
    }
}
