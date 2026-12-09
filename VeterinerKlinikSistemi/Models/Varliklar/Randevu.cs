using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Varliklar
{
    public class Randevu : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
