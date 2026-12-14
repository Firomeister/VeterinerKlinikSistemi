using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;
using VeterinerKlinikSistemi.Models.GorunumModelleri;

namespace VeterinerKlinikSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UygulamaDbContext _baglam;

        public AdminController(UygulamaDbContext baglam)
        {
            _baglam = baglam;
        }

        // ==================== KLİNİK CRUD ====================
        public async Task<IActionResult> Klinikler()
        {
            var klinikler = await _baglam.Klinikler.ToListAsync();
            return View(klinikler);
        }

        [HttpGet]
        public IActionResult KlinikEkle() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikEkle(Klinik klinik)
        {
            if (!ModelState.IsValid) return View(klinik);

            _baglam.Klinikler.Add(klinik);
            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Klinikler));
        }

        [HttpGet]
        public async Task<IActionResult> KlinikDuzenle(int id)
        {
            var klinik = await _baglam.Klinikler.FindAsync(id);
            if (klinik == null) return NotFound();
            return View(klinik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikDuzenle(Klinik klinik)
        {
            if (!ModelState.IsValid) return View(klinik);

            _baglam.Klinikler.Update(klinik);
            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Klinikler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikSil(int id)
        {
            var klinik = await _baglam.Klinikler.FindAsync(id);
            if (klinik != null)
            {
                _baglam.Klinikler.Remove(klinik);
                await _baglam.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Klinikler));
        }

        // ==================== HİZMET CRUD ====================
        public async Task<IActionResult> Hizmetler()
        {
            var hizmetler = await _baglam.Hizmetler
                .Include(h => h.Klinik)
                .ToListAsync();
            return View(hizmetler);
        }

        [HttpGet]
        public async Task<IActionResult> HizmetEkle()
        {
            ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetEkle(Hizmet hizmet)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad", hizmet.KlinikId);
                return View(hizmet);
            }

            _baglam.Hizmetler.Add(hizmet);
            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Hizmetler));
        }

        [HttpGet]
        public async Task<IActionResult> HizmetDuzenle(int id)
        {
            var hizmet = await _baglam.Hizmetler.FindAsync(id);
            if (hizmet == null) return NotFound();

            ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad", hizmet.KlinikId);
            return View(hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetDuzenle(Hizmet hizmet)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad", hizmet.KlinikId);
                return View(hizmet);
            }

            _baglam.Hizmetler.Update(hizmet);
            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Hizmetler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetSil(int id)
        {
            var hizmet = await _baglam.Hizmetler.FindAsync(id);
            if (hizmet != null)
            {
                _baglam.Hizmetler.Remove(hizmet);
                await _baglam.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Hizmetler));
        }

        // ==================== VETERİNER CRUD ====================
        public async Task<IActionResult> Veterinerler()
        {
            var veterinerler = await _baglam.Veterinerler
                .Include(v => v.Klinik)
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .Include(v => v.MusaitlikSaatleri)
                .ToListAsync();

            return View(veterinerler);
        }

        [HttpGet]
        public async Task<IActionResult> VeterinerEkle()
        {
            ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad");
            ViewBag.Hizmetler = await _baglam.Hizmetler.ToListAsync();
            return View(new VeterinerFormVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerEkle(VeterinerFormVm model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad", model.KlinikId);
                ViewBag.Hizmetler = await _baglam.Hizmetler.ToListAsync();
                return View(model);
            }

            var veteriner = new Veteriner
            {
                AdSoyad = model.AdSoyad,
                UzmanlikAlani = model.UzmanlikAlani,
                Biyografi = model.Biyografi,
                KlinikId = model.KlinikId
            };

            _baglam.Veterinerler.Add(veteriner);
            await _baglam.SaveChangesAsync();

            // Seçilen hizmetleri VeterinerHizmet ara tablosuna kaydet
            foreach (var hizmetId in model.SeciliHizmetIdleri)
            {
                _baglam.VeterinerHizmetler.Add(new VeterinerHizmet
                {
                    VeterinerId = veteriner.Id,
                    HizmetId = hizmetId
                });
            }
            await _baglam.SaveChangesAsync();

            return RedirectToAction(nameof(Veterinerler));
        }

        [HttpGet]
        public async Task<IActionResult> VeterinerDuzenle(int id)
        {
            var veteriner = await _baglam.Veterinerler
                .Include(v => v.VeterinerHizmetler)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veteriner == null) return NotFound();

            var model = new VeterinerFormVm
            {
                Id = veteriner.Id,
                AdSoyad = veteriner.AdSoyad,
                UzmanlikAlani = veteriner.UzmanlikAlani,
                Biyografi = veteriner.Biyografi,
                KlinikId = veteriner.KlinikId,
                SeciliHizmetIdleri = veteriner.VeterinerHizmetler.Select(vh => vh.HizmetId).ToList()
            };

            ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad", model.KlinikId);
            ViewBag.Hizmetler = await _baglam.Hizmetler.ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerDuzenle(VeterinerFormVm model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = new SelectList(await _baglam.Klinikler.ToListAsync(), "Id", "Ad", model.KlinikId);
                ViewBag.Hizmetler = await _baglam.Hizmetler.ToListAsync();
                return View(model);
            }

            var veteriner = await _baglam.Veterinerler
                .Include(v => v.VeterinerHizmetler)
                .FirstOrDefaultAsync(v => v.Id == model.Id);

            if (veteriner == null) return NotFound();

            veteriner.AdSoyad = model.AdSoyad;
            veteriner.UzmanlikAlani = model.UzmanlikAlani;
            veteriner.Biyografi = model.Biyografi;
            veteriner.KlinikId = model.KlinikId;

            // Eski hizmet atamalarını temizleyip yenilerini ekle
            _baglam.VeterinerHizmetler.RemoveRange(veteriner.VeterinerHizmetler);
            foreach (var hizmetId in model.SeciliHizmetIdleri)
            {
                _baglam.VeterinerHizmetler.Add(new VeterinerHizmet
                {
                    VeterinerId = veteriner.Id,
                    HizmetId = hizmetId
                });
            }

            await _baglam.SaveChangesAsync();
            return RedirectToAction(nameof(Veterinerler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerSil(int id)
        {
            var veteriner = await _baglam.Veterinerler
                .Include(v => v.VeterinerHizmetler)
                .Include(v => v.MusaitlikSaatleri)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veteriner != null)
            {
                _baglam.VeterinerHizmetler.RemoveRange(veteriner.VeterinerHizmetler);
                _baglam.VeterinerMusaitlikler.RemoveRange(veteriner.MusaitlikSaatleri);
                _baglam.Veterinerler.Remove(veteriner);
                await _baglam.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Veterinerler));
        }

        // ==================== VETERİNER MÜSAİTLİK SAATLERİ ====================
        [HttpGet]
        public async Task<IActionResult> VeterinerMusaitlik(int id)
        {
            var veteriner = await _baglam.Veterinerler
                .Include(v => v.MusaitlikSaatleri)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veteriner == null) return NotFound();
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikEkle(int veterinerId, DayOfWeek gun, TimeSpan baslangicSaati, TimeSpan bitisSaati)
        {
            if (baslangicSaati >= bitisSaati)
            {
                TempData["Hata"] = "Başlangıç saati, bitiş saatinden önce olmalıdır.";
                return RedirectToAction(nameof(VeterinerMusaitlik), new { id = veterinerId });
            }

            var yeniMusaitlik = new VeterinerMusaitlik
            {
                VeterinerId = veterinerId,
                Gun = gun,
                BaslangicSaati = baslangicSaati,
                BitisSaati = bitisSaati
            };

            _baglam.VeterinerMusaitlikler.Add(yeniMusaitlik);
            await _baglam.SaveChangesAsync();

            return RedirectToAction(nameof(VeterinerMusaitlik), new { id = veterinerId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikSil(int id, int veterinerId)
        {
            var musaitlik = await _baglam.VeterinerMusaitlikler.FindAsync(id);
            if (musaitlik != null)
            {
                _baglam.VeterinerMusaitlikler.Remove(musaitlik);
                await _baglam.SaveChangesAsync();
            }
            return RedirectToAction(nameof(VeterinerMusaitlik), new { id = veterinerId });
        }
    }
}