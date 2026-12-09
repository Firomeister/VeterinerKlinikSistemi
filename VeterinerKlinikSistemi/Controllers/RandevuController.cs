using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Controllers
{
    public class RandevuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
