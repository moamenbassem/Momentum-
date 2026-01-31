using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Repository.Base;

namespace ProjectManagement.Repository
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        protected readonly AppDbContext db;
        public UnitOfWork(AppDbContext _db)
        {
            db = _db;
            PojRepo = new MainRepository<Project>(_db);
            TaskItemRepo = new MainRepository<TaskItem>(_db);
            ApplicationUserRepo = new MainRepository<ApplicationUser>(_db);
        }

        public IRepository<Project> PojRepo {  get; private set; }

        public IRepository<TaskItem> TaskItemRepo {  get; private set; }

        public IRepository<ApplicationUser> ApplicationUserRepo { get; private set; }


        public void Commit()
        {
            db.SaveChanges();
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}
