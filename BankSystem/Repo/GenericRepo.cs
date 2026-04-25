using BankSystem.Models.Data;
using BankSystem.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Repo
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext _context;
        readonly DbSet<T> db;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
            db = _context.Set<T>();
        }

        public async Task Create(T entity)
        {
           await db.AddAsync(entity);
        }

        public void Delete(T entity)
        {
           db.Remove(entity);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await db.ToListAsync();
        }

        public async Task<T> GetByID(int id)
        {
            return await db.FindAsync(id);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
           db.Update(entity);
        }
    }
}
