using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectManagement.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        public string Description { get; set; }

        public string? Status { get; set; }


        [ForeignKey("project")]
        public int projectId { get; set; }
        public virtual Project? project { get; set; }

        [ForeignKey("user")]
        public string? userId { get; set; }
        public virtual ApplicationUser? user { get; set; } 
    }
}
