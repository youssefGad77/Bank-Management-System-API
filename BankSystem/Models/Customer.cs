using System.ComponentModel.DataAnnotations;

namespace BankSystem.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string ?Phone { get; set; }

        public IEnumerable<BankAccount> ?Accounts { get; set; }

        public Card ?Card { get; set; }
    }
}
