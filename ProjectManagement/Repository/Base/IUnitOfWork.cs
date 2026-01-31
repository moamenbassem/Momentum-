using ProjectManagement.Models;

namespace ProjectManagement.Repository.Base
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Project> PojRepo { get; }
        IRepository<TaskItem> TaskItemRepo { get; }
        IRepository<ApplicationUser> ApplicationUserRepo { get; }

        public void Commit();
    }
}
