using BankSystem.Models;
using BankSystem.Models.Data;
using BankSystem.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Repo
{
    public class BankAccountRepo : GenericRepo<BankAccount>, IBankAccountRepo
    {
        public BankAccountRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<BankAccount>> GetAccountsDepAndDrawsAndBalance()
        {
            var accs = await _context.BankAccounts.Include(x=>x.Transactions).ToListAsync();
            return accs;
        }

        public async Task<IEnumerable<BankAccount>> GetAccountsWithCustomersAndTrans()
        {
            var accs = await _context.BankAccounts.Include(x=>x.Customer).Include(x=>x.Transactions).ToListAsync();
            return accs;
        }
    }
}
