using BankSystem.Models;
using BankSystem.Models.Data;
using BankSystem.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Repo
{
    public class CustomerRepo : GenericRepo<Customer>, ICustomerRepo
    {
        public CustomerRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Customer> FindCat(int id)
        {
            return await _context.Customers.Include(x => x.Accounts).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Customer>> GetCustomersSpendingGroupByAcc()
        {
            var c = await _context.Customers.Include(x=>x.Accounts).ThenInclude(x=>x.Transactions).ToListAsync();
            return c;
        }

        public async Task<IEnumerable<Customer>> GetCustomerWIthCardsAndAccountsTotalAmountInTrans()
        {
            var c = await _context.Customers.Include(x=> x.Accounts).ThenInclude(x=>x.Transactions).Include(x=>x.Card).ToListAsync();
            return c;
        }

        public async Task<IEnumerable<Customer>> GetUnique()
        {
            var c = await _context.Customers.Include(x=>x.Accounts).ThenInclude(x=>x.Transactions).Where(x=>x.Accounts
            .Select(x=>x.Transactions).Count() > 0).Distinct().ToListAsync();
            return c;
        }
    }
}
