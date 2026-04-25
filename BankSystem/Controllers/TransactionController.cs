using BankSystem.Models;
using BankSystem.Models.DTOs;
using BankSystem.Repo.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        readonly ITransactionRepo _transactionRepo;
        readonly IBankAccountRepo _bankAccountRepo;
        readonly ICustomerRepo _customerRepo;

        public TransactionController(ITransactionRepo transactionRepo , IBankAccountRepo  db , ICustomerRepo dbs)
        {
            _transactionRepo = transactionRepo;
            _bankAccountRepo = db;
            _customerRepo = dbs;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrans(Transaction_DTO_Post dto)
        {
            var accID = await _bankAccountRepo.GetByID(dto.BankAccountID);
            if (accID == null) return NotFound("There Is no Acc with this ID");
            var trans = new Transaction
            {
                Type = dto.Type,
                Amount = dto.Amount,
                Date = dto.Date,
                BankAccountID = dto.BankAccountID
            };

           

            await _transactionRepo.Create(trans);
            await _transactionRepo.Save();

            return StatusCode(201);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var t = await _transactionRepo.GetTransWithCustAndAccs();
            if (t == null) return NotFound();

            var transactions = t.Select(x=> new 
            {
                Id = x.Id,
                Type = x.Type,
                Amount = x.Amount,
                Date = x.Date,
                Account = new 
                {
                    Id = x.BankAccount.Id,
                    CardNumber = x.BankAccount.CardNumber,
                    Balance = x.BankAccount.Balance,
                    
                },
                Customers = new 
                {
                    Id = x.BankAccount.Customer.Id,
                    Name = x.BankAccount.Customer.Name,
                    Email = x.BankAccount.Customer.Email,
                    Phone = x.BankAccount.Customer.Phone
                }
            }).ToList();
            return Ok(transactions);
        }

        [HttpGet("GetSummary")]
        public async Task<IActionResult> GetSummary()
        {
            var t = await _transactionRepo.GetSummary();
            if (t == null) return NotFound();

            var trans = t.GroupBy(x => x.Type).Select(x => new
            {
                Type = x.Key,
                Account = x.Select(x => new Account_DTO_GetSummary
                {
                    Id = x.BankAccount.Id,
                    CardNumber = x.BankAccount.CardNumber,
                    Balance = x.BankAccount.Balance,
                    CustomerID = x.BankAccount.CustomerID,
                    Transactions = x.BankAccount.Transactions.Select(x => new Transaction_DTO_GetSummary
                    {
                        Id = x.Id,
                        Type = x.Type,
                        Amount = x.Amount,
                        Date = x.Date
                    }).ToList(),
                }).ToList()

            }).ToList();

            return Ok(trans);
        }
        [HttpGet("GetUnique")]
        public async Task<IActionResult> GetUniquee()
        {
            var c = await _customerRepo.GetUnique();
            if (c == null) return NotFound();

            var cust = c.Select(x => new 
            {
                Id= x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
            }).ToList();
            return Ok(cust);
        }

        [HttpGet("Daily")]
        public async Task<IActionResult> Daily()
        {
            var trans = await _transactionRepo.GetAll();
            if (trans == null) return NotFound();

            var res = trans.GroupBy(x => x.Date).Select(x => new
            {
                Date = x.Key,
                TotalDeposit = x.Where(x => x.Type == "Deposit").Sum(x => x.Amount),
                TotalWithDraw = x.Where(x => x.Type == "WithDraw").Sum(x => x.Amount),
            });
            return Ok(res);
        }
    }
}
