using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models.GorunumModelleri;
using VeterinerKlinikSistemi.Models.Varliklar;

namespace VeterinerKlinikSistemi.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<UygulamaKullanicisi> _kullaniciYoneticisi;
        private readonly SignInManager<UygulamaKullanicisi> _oturumYoneticisi;

        public HesapController(
            UserManager<UygulamaKullanicisi> kullaniciYoneticisi,
            SignInManager<UygulamaKullanicisi> oturumYoneticisi)
        {
            _kullaniciYoneticisi = kullaniciYoneticisi;
            _oturumYoneticisi = oturumYoneticisi;
        }

        [HttpGet]
        public IActionResult GirisYap() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GirisYap(GirisVm model)
        {
            if (!ModelState.IsValid) return View(model);

            var sonuc = await _oturumYoneticisi.PasswordSignInAsync(
                model.Eposta, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);

            if (sonuc.Succeeded)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        [HttpGet]
        public IActionResult KayitOl() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KayitOl(KayitVm model)
        {
            if (!ModelState.IsValid) return View(model);

            var yeniKullanici = new UygulamaKullanicisi
            {
                UserName = model.Eposta,
                Email = model.Eposta,
                AdSoyad = model.AdSoyad
            };

            var sonuc = await _kullaniciYoneticisi.CreateAsync(yeniKullanici, model.Sifre);
            if (sonuc.Succeeded)
            {
                await _kullaniciYoneticisi.AddToRoleAsync(yeniKullanici, "Uye");
                await _oturumYoneticisi.SignInAsync(yeniKullanici, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CikisYap()
        {
            await _oturumYoneticisi.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult ErisimEngellendi() => View();
    }
}