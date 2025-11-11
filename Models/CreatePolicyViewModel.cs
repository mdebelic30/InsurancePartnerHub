using System.ComponentModel.DataAnnotations;

namespace InsurancePartnerHub.Models
{
    public class CreatePolicyViewModel
    {
        [Required(ErrorMessage = "Partner je obavezan")]
        public int PartnerId { get; set; }

        [Required(ErrorMessage = "Broj police je obavezan")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Broj police mora imati između 10 i 15 znakova")]
        public string PolicyNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Iznos police je obavezan")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Iznos police mora biti veći od 0")]
        public decimal PolicyAmount { get; set; }

        public string? PartnerFullName { get; set; }
    }
}