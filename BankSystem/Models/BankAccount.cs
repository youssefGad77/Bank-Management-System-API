using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.Models
{
    [Index(nameof(CardNumber),IsUnique =true)]
    public class BankAccount
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        [Range(0,double.MaxValue)]
        [DefaultValue(0)]
        public decimal Balance { get; set; }

        public int CustomerID { get; set; }
        [ForeignKey("CustomerID")]
        public Customer ? Customer {  get; set; }

        public IEnumerable<Transaction> ?Transactions { get; set; }
    }
}
