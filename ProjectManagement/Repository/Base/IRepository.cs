namespace ProjectManagement.Repository.Base
{
    public interface IRepository<T> where T : class
    {
        public T GetById (int id);
        public IEnumerable<T> GetAll();
        public void Add(T entity);
        public void Remove(T entity);
        public void RemoveList(IEnumerable<T> values);
        public void Update(T entity);
        public T GetBySId(string id);

    }
}
