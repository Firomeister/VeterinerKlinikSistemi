using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.Veri
{
    public class UygulamaDbContext : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
