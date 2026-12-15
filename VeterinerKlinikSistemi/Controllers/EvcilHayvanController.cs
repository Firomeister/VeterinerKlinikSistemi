using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize]
    public class EvcilHayvanController : Controller
    {
        private readonly UygulamaDbContext _baglam;
        private readonly UserManager<UygulamaKullanicisi> _kullaniciYoneticisi;

        public EvcilHayvanController(
            UygulamaDbContext baglam,
            UserManager<UygulamaKullanicisi> kullaniciYoneticisi)
        {
            _baglam = baglam;
            _kullaniciYoneticisi = kullaniciYoneticisi;
        }

        // ==================== EVCİL HAYVAN CRUD ====================
        public async Task<IActionResult> Index()
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);

            var hayvanlar = await _baglam.EvcilHayvanlar
                .Include(e => e.AsiKayitlari)
                .Where(e => e.SahipId == kullaniciId)
                .ToListAsync();

            return View(hayvanlar);
        }

        [HttpGet]
        public IActionResult Ekle() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(EvcilHayvan hayvan)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            hayvan.SahipId = kullaniciId ?? string.Empty;

            // SahipId sunucu tarafında atandığı için doğrulamadan çıkarıyoruz
            ModelState.Remove(nameof(EvcilHayvan.SahipId));

            if (!ModelState.IsValid) return View(hayvan);

            _baglam.EvcilHayvanlar.Add(hayvan);
            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var hayvan = await _baglam.EvcilHayvanlar
                .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == kullaniciId);

            if (hayvan == null) return NotFound();
            return View(hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(EvcilHayvan hayvan)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var mevcutHayvan = await _baglam.EvcilHayvanlar
                .FirstOrDefaultAsync(e => e.Id == hayvan.Id && e.SahipId == kullaniciId);

            if (mevcutHayvan == null) return NotFound();

            ModelState.Remove(nameof(EvcilHayvan.SahipId));
            if (!ModelState.IsValid) return View(hayvan);

            mevcutHayvan.Ad = hayvan.Ad;
            mevcutHayvan.Tur = hayvan.Tur;
            mevcutHayvan.Irk = hayvan.Irk;
            mevcutHayvan.DogumTarihi = hayvan.DogumTarihi;
            mevcutHayvan.Kilo = hayvan.Kilo;

            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var hayvan = await _baglam.EvcilHayvanlar
                .Include(e => e.AsiKayitlari)
                .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == kullaniciId);

            if (hayvan != null)
            {
                _baglam.AsiKayitlari.RemoveRange(hayvan.AsiKayitlari);
                _baglam.EvcilHayvanlar.Remove(hayvan);
                await _baglam.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ==================== AŞI KAYITLARI ====================
        [HttpGet]
        public async Task<IActionResult> AsiKayitlari(int id)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var hayvan = await _baglam.EvcilHayvanlar
                .Include(e => e.AsiKayitlari)
                .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == kullaniciId);

            if (hayvan == null) return NotFound();
            return View(hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiEkle(int evcilHayvanId, string asiAdi, DateTime yapildigiTarih, DateTime? sonrakiDozTarihi, string? notlar)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var hayvan = await _baglam.EvcilHayvanlar
                .FirstOrDefaultAsync(e => e.Id == evcilHayvanId && e.SahipId == kullaniciId);

            if (hayvan == null) return NotFound();

            if (string.IsNullOrWhiteSpace(asiAdi))
            {
                TempData["Hata"] = "Aşı adı boş bırakılamaz.";
                return RedirectToAction(nameof(AsiKayitlari), new { id = evcilHayvanId });
            }

            var yeniAsi = new AsiKaydi
            {
                EvcilHayvanId = evcilHayvanId,
                AsiAdi = asiAdi,
                YapildigiTarih = yapildigiTarih,
                SonrakiDozTarihi = sonrakiDozTarihi,
                Notlar = notlar
            };

            _baglam.AsiKayitlari.Add(yeniAsi);
            await _baglam.SaveChangesAsync();

            return RedirectToAction(nameof(AsiKayitlari), new { id = evcilHayvanId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiSil(int id, int evcilHayvanId)
        {
            var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
            var asi = await _baglam.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == kullaniciId);

            if (asi != null)
            {
                _baglam.AsiKayitlari.Remove(asi);
                await _baglam.SaveChangesAsync();
            }

            return RedirectToAction(nameof(AsiKayitlari), new { id = evcilHayvanId });
        }
    }
}