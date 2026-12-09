using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Servisler.Uygulamalar
{
    public class RandevuServisi : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
