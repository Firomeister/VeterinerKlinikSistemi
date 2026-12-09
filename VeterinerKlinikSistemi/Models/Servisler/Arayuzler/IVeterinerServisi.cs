using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Servisler.Arayuzler
{
    public class IVeterinerServisi : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
