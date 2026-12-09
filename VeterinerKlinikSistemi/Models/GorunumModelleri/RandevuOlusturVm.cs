using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.GorunumModelleri
{
    public class RandevuOlusturVm : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
