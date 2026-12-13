using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;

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
    }
}