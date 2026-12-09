using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Varliklar
{
    public class EvcilHayvan : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
