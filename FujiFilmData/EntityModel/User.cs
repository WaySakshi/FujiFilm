using System;
using System.ComponentModel.DataAnnotations;

namespace FujiFilmData.EntityModel
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }

        [Required, StringLength(50)]
        public string PhoneNumber { get; set; }

        [Required, StringLength(50)]
        public string Email { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; }

        [StringLength(200)]
        public string Password { get; set; }

        [StringLength(200)]
        public string ConfirmPassword { get; set; }

        public bool IsActive { get; set; }

        [StringLength(50)]
        public string? WorkStation { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int RoleId { get; set; }
    }
}
