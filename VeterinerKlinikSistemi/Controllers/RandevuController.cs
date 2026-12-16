using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.GorunumModelleri;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly UygulamaDbContext _baglam;
        private readonly UserManager<UygulamaKullanicisi> _kullaniciYoneticisi;

        public RandevuController(
            UygulamaDbContext baglam,
            UserManager<UygulamaKullanicisi> kullaniciYoneticisi)
        {
            _baglam = baglam;
            _kullaniciYoneticisi = kullaniciYoneticisi;
        }

        // ==================== ÜYE: RANDEVULARIM ====================
        public async Task<IActionResult> Index()
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);

            var randevular = await _baglam.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == kullaniciId)
                .OrderByDescending(r => r.RandevuTarihi)
                .ToListAsync();

            return View(randevular);
        }

        // ==================== ÜYE: RANDEVU OLUŞTUR ====================
        [HttpGet]
        public async Task<IActionResult> Olustur()
        {
            await SecimListeleriniDoldurAsync();
            return View(new RandevuOlusturVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(RandevuOlusturVm model)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);

            if (!ModelState.IsValid)
            {
                await SecimListeleriniDoldurAsync(model);
                return View(model);
            }

            if (model.RandevuTarihi <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(model.RandevuTarihi), "Geçmiş bir tarih için randevu alınamaz.");
                await SecimListeleriniDoldurAsync(model);
                return View(model);
            }

            // 1. Evcil hayvan gerçekten bu kullanıcıya mı ait?
            var hayvan = await _baglam.EvcilHayvanlar
                .FirstOrDefaultAsync(e => e.Id == model.EvcilHayvanId && e.SahipId == kullaniciId);
            if (hayvan == null)
            {
                ModelState.AddModelError(nameof(model.EvcilHayvanId), "Geçersiz evcil hayvan seçimi.");
                await SecimListeleriniDoldurAsync(model);
                return View(model);
            }

            // 2. Hizmet var mı ve seçilen veteriner bu hizmeti veriyor mu?
            var hizmet = await _baglam.Hizmetler.FindAsync(model.HizmetId);
            var hizmetVeriyorMu = await _baglam.VeterinerHizmetler
                .AnyAsync(vh => vh.VeterinerId == model.VeterinerId && vh.HizmetId == model.HizmetId);

            if (hizmet == null || !hizmetVeriyorMu)
            {
                ModelState.AddModelError(nameof(model.HizmetId), "Seçilen veteriner bu hizmeti vermemektedir.");
                await SecimListeleriniDoldurAsync(model);
                return View(model);
            }

            // 3. Veteriner o gün ve saatte müsait mi?
            var randevuBaslangic = model.RandevuTarihi;
            var randevuBitis = randevuBaslangic.AddMinutes(hizmet.SureDakika);
            var gun = randevuBaslangic.DayOfWeek;

            var gunlukMusaitlikler = await _baglam.VeterinerMusaitlikler
                .Where(m => m.VeterinerId == model.VeterinerId && m.Gun == gun)
                .ToListAsync();

            bool musaitMi = gunlukMusaitlikler.Any(m =>
                randevuBaslangic.TimeOfDay >= m.BaslangicSaati &&
                randevuBitis.TimeOfDay <= m.BitisSaati);

            if (!musaitMi)
            {
                ModelState.AddModelError(nameof(model.RandevuTarihi), "Seçilen veteriner bu gün ve saat aralığında çalışmamaktadır.");
                await SecimListeleriniDoldurAsync(model);
                return View(model);
            }

            // 4. Saat çakışması kontrolü (SQLite uyumu için o günün randevularını bellekte kontrol ediyoruz)
            var gunBaslangic = randevuBaslangic.Date;
            var gunBitis = gunBaslangic.AddDays(1);

            var mevcutRandevular = await _baglam.Randevular
                .Where(r => r.VeterinerId == model.VeterinerId
                         && r.Durum != RandevuDurumu.Reddedildi
                         && r.RandevuTarihi >= gunBaslangic
                         && r.RandevuTarihi < gunBitis)
                .ToListAsync();

            bool cakisiyorMu = mevcutRandevular.Any(r =>
            {
                var mevcutBaslangic = r.RandevuTarihi;
                var mevcutBitis = r.RandevuTarihi.AddMinutes(r.SureDakika);
                return randevuBaslangic < mevcutBitis && randevuBitis > mevcutBaslangic;
            });

            if (cakisiyorMu)
            {
                ModelState.AddModelError(nameof(model.RandevuTarihi), "Bu saat aralığında veterinerin başka bir randevusu bulunmaktadır.");
                await SecimListeleriniDoldurAsync(model);
                return View(model);
            }

            // Tüm kontroller geçti -> Randevuyu kaydet
            var yeniRandevu = new Randevu
            {
                EvcilHayvanId = model.EvcilHayvanId,
                VeterinerId = model.VeterinerId,
                HizmetId = model.HizmetId,
                RandevuTarihi = randevuBaslangic,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _baglam.Randevular.Add(yeniRandevu);
            await _baglam.SaveChangesAsync();

            TempData["Basari"] = "Randevu talebiniz başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var randevu = await _baglam.Randevular
                .Include(r => r.EvcilHayvan)
                .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan != null && r.EvcilHayvan.SahipId == kullaniciId);

            if (randevu != null && randevu.Durum == RandevuDurumu.Bekliyor)
            {
                _baglam.Randevular.Remove(randevu);
                await _baglam.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ==================== ADMİN / VETERİNER: RANDEVU YÖNETİMİ ====================
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Yonetim()
        {
            var randevular = await _baglam.Randevular
                .Include(r => r.EvcilHayvan)
                    .ThenInclude(e => e!.Sahip)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .OrderByDescending(r => r.RandevuTarihi)
                .ToListAsync();

            return View(randevular);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, RandevuDurumu yeniDurum, string? muayeneNotu)
        {
            var randevu = await _baglam.Randevular.FindAsync(id);
            if (randevu != null)
            {
                randevu.Durum = yeniDurum;
                if (!string.IsNullOrWhiteSpace(muayeneNotu))
                {
                    randevu.MuayeneNotu = muayeneNotu;
                }
                await _baglam.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Yonetim));
        }

        private async Task SecimListeleriniDoldurAsync(RandevuOlusturVm? model = null)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);

            var hayvanlar = await _baglam.EvcilHayvanlar
                .Where(e => e.SahipId == kullaniciId)
                .ToListAsync();

            ViewBag.EvcilHayvanlar = new SelectList(hayvanlar, "Id", "Ad", model?.EvcilHayvanId);
            ViewBag.Veterinerler = new SelectList(await _baglam.Veterinerler.ToListAsync(), "Id", "AdSoyad", model?.VeterinerId);
            ViewBag.Hizmetler = new SelectList(await _baglam.Hizmetler.ToListAsync(), "Id", "Ad", model?.HizmetId);
        }
    }
}