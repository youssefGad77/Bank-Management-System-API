using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BankSystem.Models.DTOs
{
    public class Transaction_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int BankAccountID { get; set; }
        
    }
    public class Transaction_DTO_GetSummary
    {
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;


    }

    public class Transaction_DTO_Post
    {
        [Required]
        public string Type { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int BankAccountID { get; set; }

    }
}
