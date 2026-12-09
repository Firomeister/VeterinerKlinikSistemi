using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Varliklar
{
    public class Veteriner : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
