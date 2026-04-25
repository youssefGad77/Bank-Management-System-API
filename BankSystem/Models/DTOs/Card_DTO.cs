using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace BankSystem.Models.DTOs
{
    public class Card_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        [Required]
        public DateTime ExpireDate { get; set; }
        [DefaultValue(true)]
        public bool IsActive { get; set; }

        public int CustomerID { get; set; }
    }
}
