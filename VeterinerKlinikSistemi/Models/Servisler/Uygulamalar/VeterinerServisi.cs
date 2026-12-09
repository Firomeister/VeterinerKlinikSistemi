using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Servisler.Uygulamalar
{
    public class VeterinerServisi : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
