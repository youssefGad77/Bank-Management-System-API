namespace BankSystem.Repo.IRepo
{
    public interface IGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetByID(int id);
        Task Create(T entity);
        void Delete(T entity);
        void Update(T entity);
        Task Save();
    }
}
