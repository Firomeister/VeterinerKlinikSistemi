using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Controllers.Api
{
    public class RandevuApiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
