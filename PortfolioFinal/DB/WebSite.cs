using System.ComponentModel.DataAnnotations;

namespace PortfolioFinal.DB
{
    public class WebSite
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string GitLink { get; set; } = string.Empty;
        public byte[]? Image { get; set; }

        public byte[]? Image2 { get; set; }
    }
}
