using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;

namespace VeterinerKlinikSistemi.Models.Servisler
{
    public class VeterinerServisi
    {
        private readonly UygulamaDbContext _baglam;

        public VeterinerServisi(UygulamaDbContext baglam)
        {
            _baglam = baglam;
        }

        // 1. Belirli bir hizmet ve tarihte uygun veteriner ve saatleri getirir
        public async Task<string> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
        {
            var gun = tarih.DayOfWeek;
            var uygunVeterinerler = await _baglam.Veterinerler
                .Include(v => v.VeterinerHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId)
                         && v.MusaitlikSaatleri.Any(m => m.Gun == gun))
                .ToListAsync();

            if (!uygunVeterinerler.Any())
                return $"{tarih:dd.MM.yyyy} tarihinde bu hizmet için uygun veteriner bulunamadı.";

            var satirlar = new List<string>();
            foreach (var v in uygunVeterinerler)
            {
                var saatler = v.MusaitlikSaatleri
                    .Where(m => m.Gun == gun)
                    .Select(m => $"{m.BaslangicSaati:hh\\:mm}-{m.BitisSaati:hh\\:mm}");
                satirlar.Add($"{v.AdSoyad} ({v.UzmanlikAlani}): {string.Join(", ", saatler)}");
            }

            return string.Join(" | ", satirlar);
        }

        // 2. Evcil hayvanın geçmiş ve yaklaşan aşı takvimini getirir
        public async Task<string> AsiTakvimiGetirAsync(string hayvanAdi, string? kullaniciId = null)
        {
            var sorgu = _baglam.EvcilHayvanlar
                .Include(e => e.AsiKayitlari)
                .Where(e => e.Ad.ToLower() == hayvanAdi.ToLower());

            if (!string.IsNullOrEmpty(kullaniciId))
                sorgu = sorgu.Where(e => e.SahipId == kullaniciId);

            var hayvan = await sorgu.FirstOrDefaultAsync();
            if (hayvan == null)
                return $"'{hayvanAdi}' adında bir evcil hayvan kaydı bulunamadı.";

            if (!hayvan.AsiKayitlari.Any())
                return $"{hayvan.Ad} için kayıtlı aşı bulunmamaktadır.";

            var asilar = hayvan.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => $"{a.AsiAdi} (Yapıldı: {a.YapildigiTarih:dd.MM.yyyy}, Sonraki Doz: {(a.SonrakiDozTarihi.HasValue ? a.SonrakiDozTarihi.Value.ToString("dd.MM.yyyy") : "Yok")})");

            return $"{hayvan.Ad} Aşı Takvimi: " + string.Join(" | ", asilar);
        }

        // 3. Çakışma kontrolü yaparak "Bekliyor" durumunda randevu oluşturur (Veri yazan araç)
        public async Task<string> RandevuOlusturAsync(int evcilHayvanId, int veterinerId, int hizmetId, DateTime randevuTarihi)
        {
            var hizmet = await _baglam.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null) return "Hata: Seçilen hizmet bulunamadı.";

            var bitis = randevuTarihi.AddMinutes(hizmet.SureDakika);
            var gun = randevuTarihi.DayOfWeek;

            var musaitMi = await _baglam.VeterinerMusaitlikler
                .Where(m => m.VeterinerId == veterinerId && m.Gun == gun)
                .ToListAsync();

            if (!musaitMi.Any(m => randevuTarihi.TimeOfDay >= m.BaslangicSaati && bitis.TimeOfDay <= m.BitisSaati))
                return "Hata: Veteriner seçilen gün ve saat aralığında çalışmamaktadır.";

            var gunBaslangic = randevuTarihi.Date;
            var mevcutlar = await _baglam.Randevular
                .Where(r => r.VeterinerId == veterinerId
                         && r.Durum != RandevuDurumu.Reddedildi
                         && r.RandevuTarihi >= gunBaslangic
                         && r.RandevuTarihi < gunBaslangic.AddDays(1))
                .ToListAsync();

            if (mevcutlar.Any(r => randevuTarihi < r.RandevuTarihi.AddMinutes(r.SureDakika) && bitis > r.RandevuTarihi))
                return "Hata: Bu saat aralığında veterinerin başka bir randevusu bulunmaktadır (Çakışma).";

            var yeniRandevu = new Randevu
            {
                EvcilHayvanId = evcilHayvanId,
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                RandevuTarihi = randevuTarihi,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _baglam.Randevular.Add(yeniRandevu);
            await _baglam.SaveChangesAsync();

            return $"Başarılı: #{yeniRandevu.Id} numaralı randevu 'Bekliyor' durumunda oluşturuldu ({randevuTarihi:dd.MM.yyyy HH:mm}).";
        }
    }
}