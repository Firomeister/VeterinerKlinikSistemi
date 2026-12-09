using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Servisler.Arayuzler
{
    public class IRandevuServisi : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
