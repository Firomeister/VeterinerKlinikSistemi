using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Controllers.Api
{
    public class RazorApiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
