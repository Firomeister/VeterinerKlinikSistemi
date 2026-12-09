using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Varliklar
{
    public class Hizmet : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
