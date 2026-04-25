using System.ComponentModel.DataAnnotations;

namespace BankSystem.Models.DTOs
{
    public class Customer_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string? Phone { get; set; }

        public IEnumerable<object>? Accounts { get; set; }

        public Card_DTO_Get? Card { get; set; }
    }
    public class Customer_DTO_POST
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
    }
}
