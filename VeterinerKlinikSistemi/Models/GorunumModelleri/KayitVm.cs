using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.GorunumModelleri
{
    public class KayitVm : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
