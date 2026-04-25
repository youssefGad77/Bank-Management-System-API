using BankSystem.Models;
using BankSystem.Models.DTOs;
using BankSystem.Repo.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        readonly IBankAccountRepo _bankRepo;
        readonly ICustomerRepo _customerRepo;

        public AccountController(IBankAccountRepo bankRepo, ICustomerRepo customerRepo)
        {
            _bankRepo = bankRepo;
            _customerRepo = customerRepo;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var acc = await _bankRepo.GetAccountsWithCustomersAndTrans();
            if (acc == null) return NotFound();

            var accs = acc.Select(x=> new 
            {
                Id = x.Id,
                CardNumber = x.CardNumber,
                Balance = x.Balance,
                Customer = new 
                {
                    Id = x.Customer.Id,
                    Name = x.Customer.Name,
                    Email = x.Customer.Email,
                    Phone = x.Customer.Phone
                },
                TotalTransactions = x.Transactions?.Count()
            }).ToList();
            return Ok(accs);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DelteAcc(int id)
        {
            var acc = await _bankRepo.GetByID(id);
            if (acc == null) return NotFound();

            if(acc.Balance != 0) return BadRequest("Account Have A Balance");

            _bankRepo.Delete(acc);

            await _bankRepo.Save();

            return Ok("Deleted Successs");
        }

        [HttpPost]
        public async Task<IActionResult> CreaetAcc(Account_DTO_Post dto)
        {
            var cust = await _customerRepo.GetByID(dto.CustomerID);
            if (cust == null) return NotFound("There IS no Customer With this id");

            var acc = new BankAccount
            {
                CardNumber = dto.CardNumber,
                Balance = dto.Balance,
                CustomerID = dto.CustomerID
            };

            await _bankRepo.Create(acc);
            await _bankRepo.Save();
            return StatusCode(201);
        }

        [HttpGet("/api/GetSummary")]
        public async Task<IActionResult> GetSummary()
        {
            var acc = await _bankRepo.GetAccountsDepAndDrawsAndBalance();
            if(acc == null) return NotFound();

            var accs = acc.Select(x=> new 
            {
                Id = x.Id,
                CardNumber = x.CardNumber,
                CustomerID = x.CustomerID,
                TotalDeposits = x.Transactions?.Where(x=>x.Type == "Deposit").Count(),
                TotalWithDraws = x.Transactions?.Where(x=>x.Type == "WithDraw").Count(),
                AccBalance = x.Balance

            }).ToList();
            return Ok(accs);
        }
    }
}
