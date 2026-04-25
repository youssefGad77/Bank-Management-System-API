using BankSystem.Models;
using BankSystem.Models.Data;
using BankSystem.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Repo
{
    public class TransactionRepo : GenericRepo<Models.Transaction>, ITransactionRepo
    {
        public TransactionRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Transaction>> GetSummary()
        {
            var t = await _context.Transactions.Include(x=> x.BankAccount).ThenInclude(x=>x.Customer).ToListAsync();
            return t;
        }

        public async Task<IEnumerable<Transaction>> GetTransWithCustAndAccs()
        {
            var trans  =  await _context.Transactions.Include(x=>x.BankAccount).ThenInclude(x=>x.Customer).ToListAsync();
            return trans;
        }

        
    }
}
