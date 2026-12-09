using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikSistemi.Models.McpAraclari
{
    public class VeterinerMcpAraclari : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
