using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models.Varliklar
{
    public class Veteriner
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

        public string? KullaniciId { get; set; }
        public UygulamaKullanicisi? Kullanici { get; set; }

        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        public ICollection<VeterinerHizmet> VeterinerHizmetler { get; set; } = new List<VeterinerHizmet>();
        public ICollection<VeterinerMusaitlik> MusaitlikSaatleri { get; set; } = new List<VeterinerMusaitlik>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}