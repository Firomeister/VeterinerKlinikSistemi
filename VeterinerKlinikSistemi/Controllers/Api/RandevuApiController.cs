using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;

namespace VeterinerKlinikSistemi.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RandevuApiController : ControllerBase
    {
        private readonly UygulamaDbContext _baglam;

        public RandevuApiController(UygulamaDbContext baglam)
        {
            _baglam = baglam;
        }

        // GET: /api/RandevuApi?durum=Bekliyor&veterinerId=1
        [HttpGet]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> RandevulariListele([FromQuery] RandevuDurumu? durum, [FromQuery] int? veterinerId)
        {
            var sorgu = _baglam.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .AsQueryable();

            if (durum.HasValue)
                sorgu = sorgu.Where(r => r.Durum == durum.Value);

            if (veterinerId.HasValue)
                sorgu = sorgu.Where(r => r.VeterinerId == veterinerId.Value);

            var randevular = await sorgu
                .OrderByDescending(r => r.RandevuTarihi)
                .Select(r => new
                {
                    r.Id,
                    Tarih = r.RandevuTarihi.ToString("yyyy-MM-dd HH:mm"),
                    r.SureDakika,
                    r.Ucret,
                    Durum = r.Durum.ToString(),
                    EvcilHayvan = r.EvcilHayvan != null ? r.EvcilHayvan.Ad : "-",
                    Veteriner = r.Veteriner != null ? r.Veteriner.AdSoyad : "-",
                    Hizmet = r.Hizmet != null ? r.Hizmet.Ad : "-"
                })
                .ToListAsync();

            return Ok(randevular);
        }

        // GET: /api/RandevuApi/Ozet
        [HttpGet("Ozet")]
        public async Task<IActionResult> SistemOzeti()
        {
            var ozet = new
            {
                ToplamKlinik = await _baglam.Klinikler.CountAsync(),
                ToplamVeteriner = await _baglam.Veterinerler.CountAsync(),
                ToplamHizmet = await _baglam.Hizmetler.CountAsync(),
                ToplamEvcilHayvan = await _baglam.EvcilHayvanlar.CountAsync(),
                ToplamRandevu = await _baglam.Randevular.CountAsync(),
                BekleyenRandevu = await _baglam.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Bekliyor)
            };

            return Ok(ozet);
        }
    }
}