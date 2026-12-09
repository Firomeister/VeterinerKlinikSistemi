using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Servisler.Uygulamalar
{
    public class EvcilHayvanServisi : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
