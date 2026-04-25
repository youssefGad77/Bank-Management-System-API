using BankSystem.Models;

namespace BankSystem.Repo.IRepo
{
    public interface ICustomerRepo : IGenericRepo<Customer>
    {
        Task<IEnumerable<Customer>> GetCustomerWIthCardsAndAccountsTotalAmountInTrans();
        Task<Customer> FindCat(int id);


        Task<IEnumerable<Customer>> GetCustomersSpendingGroupByAcc();

        Task<IEnumerable<Customer>> GetUnique();
    }
}
