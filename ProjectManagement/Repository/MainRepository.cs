using Microsoft.EntityFrameworkCore;
using ProjectManagement.Data;
using ProjectManagement.Repository.Base;

namespace ProjectManagement.Repository
{
    public class MainRepository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext db;
        protected readonly DbSet<T> Entity;

        public MainRepository(AppDbContext _db)
        {
            db = _db;
            Entity = _db.Set<T>();
        }
        public void Add(T row)
        {
            Entity.Add(row);
        }

        public IEnumerable<T> GetAll()
        {
            return Entity.ToList();
        }

        public T GetById(int id)
        {
            return Entity.Find(id);
        }
        public T GetBySId(string id)
        {
            return Entity.Find(id);
        }
 

        public void Remove(T row)
        {
            Entity.Remove(row);
        }

        public void RemoveList(IEnumerable<T> values)
        {
            Entity.RemoveRange(values);
        }

        public void Update(T row)
        {
            Entity.Update(row);
        }
    }
}
