using System.ComponentModel.DataAnnotations;

namespace PortfolioFinal.Templates
{
    public class ContactTemp
    {
        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }

        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Message { get; set; }
    }
}
