using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.GorunumModelleri
{
    public class VeterinerFormVm
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Biyografi { get; set; }

        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        public int KlinikId { get; set; }

        // Veterinerin verebileceği hizmetlerin ID listesi (Checkbox)
        public List<int> SeciliHizmetIdleri { get; set; } = new List<int>();
    }
}