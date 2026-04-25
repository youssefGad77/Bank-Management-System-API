using System.Transactions;

namespace BankSystem.Repo.IRepo
{
    public interface ITransactionRepo : IGenericRepo<Models.Transaction>
    {
        Task<IEnumerable<Models.Transaction>> GetTransWithCustAndAccs();

        Task<IEnumerable<Models.Transaction>> GetSummary();

    }
}
