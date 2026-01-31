using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Models;
using System.Reflection.Emit;
namespace ProjectManagement.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        

        public DbSet<Project> Projects { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Project>()
            .Property(p => p.CreatedDate)
            .HasDefaultValueSql("GETDATE()");


            builder.Entity<TaskItem>()
            .Property(p => p.Status)
            .HasDefaultValue("Pending...");



            builder.Entity<IdentityRole>().HasData(
                       new IdentityRole
                       {
                           Id = "1ad75b7b-83c3-4d6d-8884-29777f978001", // Static GUID
                           Name = "Admin",
                           NormalizedName = "ADMIN",
                           ConcurrencyStamp = "1ad75b7b-83c3-4d6d-8884-29777f978001"
                       },

                       new IdentityRole
                       {
                           Id = "2bd86c8c-94d4-5e7e-9995-30888g089112", // Static GUID
                           Name = "User",
                           NormalizedName = "USER",
                           ConcurrencyStamp = "2bd86c8c-94d4-5e7e-9995-30888g089112"

                       }
                   );

        }
            
        
    }
}
