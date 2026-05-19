using FujiFilmData.EntityModel;
using Microsoft.EntityFrameworkCore;
namespace FujiFilmData.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> FF_User { get; set; }
        public DbSet<Role> FF_Role {  get; set; }
        public DbSet<Encrypt> FF_Encrypt { get; set; }

        
    }
}
