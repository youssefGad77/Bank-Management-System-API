using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Type {  get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Amount {  get; set; }
        
        public DateTime Date { get; set; } = DateTime.Now;

        public int BankAccountID { get; set; }
        [ForeignKey("BankAccountID")]
        public BankAccount? BankAccount { get; set; }
    }
}
