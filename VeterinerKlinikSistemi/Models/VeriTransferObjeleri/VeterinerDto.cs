using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.VeriTransferObjeleri
{
    public class VeterinerDto : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
