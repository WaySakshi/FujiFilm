using System.ComponentModel.DataAnnotations;

namespace FujiFilmModel.RoleModel
{
    public class RoleViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Role Name is required")]
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }
}
