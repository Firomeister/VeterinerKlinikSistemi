using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Servisler.Arayuzler
{
    public class IEvcilHayvanServisi : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
