using BankSystem.Models;
using BankSystem.Models.DTOs;
using BankSystem.Repo.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace BankSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        readonly ICustomerRepo _customerRepo;

        public CustomerController(ICustomerRepo customerRepo)
        {
            _customerRepo = customerRepo;
        }

        [HttpGet("/api/GetCustomersAccountsCards")]
        public async Task<IActionResult> GetAll()
        {
            var c = await _customerRepo.GetCustomerWIthCardsAndAccountsTotalAmountInTrans();

            if (c == null) return NotFound();

            var custmoers = c.Select(x => new 
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Accounts = x.Accounts.Select(x => new 
                {
                    Id = x.Id,
                    CardNumber = x.CardNumber,
                    Balance = x.Balance,
                }).ToList(),
                Card = new Card_DTO_Get
                {
                    Id = x.Card.Id,
                    CardNumber = x.Card.CardNumber,
                    IsActive = x.Card.IsActive,
                    ExpireDate = x.Card.ExpireDate,
                    CustomerID = x.Card.CustomerID
                },
                TotalTransActionAmount = x.Accounts.Select(x=> x.Transactions?.Sum(x=>x.Amount)).ToList()
            }).ToList();
            return Ok(custmoers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCust(Customer_DTO_POST dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);

            var c = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
            };

            await _customerRepo.Create(c);
            await _customerRepo.Save();

            return StatusCode(201);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCust(int id , Customer_DTO_POST dto)
        {
            var c = await _customerRepo.GetByID(id);
            if (c == null) return BadRequest();

            c.Name= dto.Name;
            c.Email= dto.Email;
            c.Phone= dto.Phone;
            _customerRepo.Update(c);
            await _customerRepo.Save();

            return Ok("Updated Successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCust(int id)
        {
            var c = await _customerRepo.FindCat(id);
            if (c == null) return BadRequest();

            if (c.Accounts.Any()) return BadRequest("Can't delete it includes accounts");

            _customerRepo.Delete(c);
            await _customerRepo.Save();

            return Ok("Deleted Success");
        }

        [HttpGet("Spending-Breakdown")]
        public async Task<IActionResult> GetCust()
        {
            var c = await _customerRepo.GetCustomersSpendingGroupByAcc();
            if(c == null) return NotFound();

            var custs = c.Select(x => new 
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Accounts = x.Accounts.Select(x=> new Account_DTO_Get
                {
                    Id= x.Id,
                    CardNumber = x.CardNumber,
                    Balance = x.Balance,
                    CustomerID = x.CustomerID,
                    Transactions = x.Transactions.Select(x => new Transaction_DTO_Get
                    {
                        Id = x.Id,
                        Type = x.Type,
                        Amount = x.Amount,
                        Date = x.Date,
                        BankAccountID = x.BankAccountID
                    }).ToList(),
                }).ToList(),
            }).GroupBy(x=>x.Accounts).ToList();
            return Ok(custs);
        }
    }
}
