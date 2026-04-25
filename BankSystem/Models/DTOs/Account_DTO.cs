using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Models.DTOs
{
    [Index(nameof(CardNumber), IsUnique = true)]

    public class Account_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        [Range(0, double.MaxValue)]
        [DefaultValue(0)]
        public decimal Balance { get; set; }

        public int CustomerID { get; set; }
  

        public IEnumerable<Transaction_DTO_Get>? Transactions { get; set; }
    }
    public class Account_DTO_GetSummary
    {
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        [Range(0, double.MaxValue)]
        [DefaultValue(0)]
        public decimal Balance { get; set; }

        public int CustomerID { get; set; }


        public IEnumerable<Transaction_DTO_GetSummary>? Transactions { get; set; }
    }
    public class Account_DTO_Post
    {
        
        [Required]
        public string CardNumber { get; set; }
        [Range(0, double.MaxValue)]
        [DefaultValue(0)]
        public decimal Balance { get; set; }

        public int CustomerID { get; set; }

    }
}
