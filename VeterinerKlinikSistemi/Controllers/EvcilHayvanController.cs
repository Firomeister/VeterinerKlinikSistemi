using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Controllers
{
    public class EvcilHayvanController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
