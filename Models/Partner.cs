using System;
using System.ComponentModel.DataAnnotations;

namespace InsurancePartnerHub.Models{
    public class Partner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ime je obavezno")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Ime mora imati između 2 i 255 znakova")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prezime je obavezno")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Prezime mora imati između 2 i 255 znakova")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Adresa može imati maksimalno 500 znakova")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Broj partnera je obavezan")]
        [RegularExpression(@"^\d{20}$", ErrorMessage = "Broj partnera mora imati točno 20 znamenki")]
        public string PartnerNumber { get; set; } = string.Empty;

        [RegularExpression(@"^\d{11}$", ErrorMessage = "OIB mora imati točno 11 znamenki")]
        public string? CroatianPIN { get; set; }

        [Required(ErrorMessage = "Tip partnera je obavezan")]
        [Range(1, 2, ErrorMessage = "Tip partnera mora biti 1 (Personal) ili 2 (Legal)")]
        public int PartnerTypeId { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        [Required(ErrorMessage = "Email korisnika je obavezan")]
        [EmailAddress(ErrorMessage = "Email adresa nije u ispravnom formatu")]
        [StringLength(255, ErrorMessage = "Email može imati maksimalno 255 znakova")]
        public string CreateByUser { get; set; } = string.Empty;

        [Required(ErrorMessage = "Oznaka stranog partnera je obavezna")]
        public bool IsForeign { get; set; }  

        [StringLength(20, MinimumLength = 10, ErrorMessage = "Eksterni kod mora imati između 10 i 20 znakova")]
        public string? ExternalCode { get; set; }

        [Required(ErrorMessage = "Spol je obavezan")]
        [RegularExpression(@"^[MFN]$", ErrorMessage = "Spol mora biti M, F ili N")]
        public string Gender { get; set; } = string.Empty;
    }
}
