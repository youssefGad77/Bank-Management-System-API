using BankSystem.Models;

namespace BankSystem.Repo.IRepo
{
    public interface IBankAccountRepo : IGenericRepo<BankAccount>
    {
        Task<IEnumerable<BankAccount>> GetAccountsWithCustomersAndTrans();
        Task<IEnumerable<BankAccount>> GetAccountsDepAndDrawsAndBalance();
    }
}
