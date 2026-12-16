using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.GorunumModelleri
{
    public class RandevuOlusturVm
    {
        [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
        public int EvcilHayvanId { get; set; }

        [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
        public int HizmetId { get; set; }

        [Required(ErrorMessage = "Randevu tarih ve saati zorunludur.")]
        public DateTime RandevuTarihi { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(10);
    }
}