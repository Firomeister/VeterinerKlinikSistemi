using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Varliklar
{
    public class Klinik : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
