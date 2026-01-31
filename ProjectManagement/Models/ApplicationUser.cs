using Microsoft.AspNetCore.Identity;

namespace ProjectManagement.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        public virtual ICollection<TaskItem>? taskItems { get; set; }

    }
}
