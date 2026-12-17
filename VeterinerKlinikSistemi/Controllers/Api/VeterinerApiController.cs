using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Veri;

namespace VeterinerKlinikSistemi.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeterinerApiController : ControllerBase
    {
        private readonly UygulamaDbContext _baglam;

        public VeterinerApiController(UygulamaDbContext baglam)
        {
            _baglam = baglam;
        }

        // GET: /api/VeterinerApi?uzmanlik=Cerrahi&tarih=2026-12-21
        [HttpGet]
        public async Task<IActionResult> TumVeterinerler([FromQuery] string? uzmanlik, [FromQuery] DateTime? tarih)
        {
            var sorgu = _baglam.Veterinerler
                .Include(v => v.Klinik)
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .Include(v => v.MusaitlikSaatleri)
                .AsQueryable();

            // LINQ ile uzmanlık alanına göre filtreleme
            if (!string.IsNullOrWhiteSpace(uzmanlik))
            {
                sorgu = sorgu.Where(v => v.UzmanlikAlani.ToLower().Contains(uzmanlik.ToLower()));
            }

            // LINQ ile belirli bir tarihte müsait olan veterinerleri filtreleme
            if (tarih.HasValue)
            {
                var gun = tarih.Value.DayOfWeek;
                sorgu = sorgu.Where(v => v.MusaitlikSaatleri.Any(m => m.Gun == gun));
            }

            var sonuc = await sorgu
                .Select(v => new
                {
                    v.Id,
                    v.AdSoyad,
                    v.UzmanlikAlani,
                    Klinik = v.Klinik != null ? v.Klinik.Ad : "-",
                    Hizmetler = v.VeterinerHizmetler.Select(vh => new
                    {
                        vh.HizmetId,
                        Ad = vh.Hizmet != null ? vh.Hizmet.Ad : "-",
                        Ucret = vh.Hizmet != null ? vh.Hizmet.Ucret : 0,
                        SureDakika = vh.Hizmet != null ? vh.Hizmet.SureDakika : 0
                    }),
                    MusaitlikSaatleri = v.MusaitlikSaatleri.Select(m => new
                    {
                        Gun = m.Gun.ToString(),
                        Baslangic = m.BaslangicSaati.ToString(@"hh\:mm"),
                        Bitis = m.BitisSaati.ToString(@"hh\:mm")
                    })
                })
                .ToListAsync();

            return Ok(sonuc);
        }

        // GET: /api/VeterinerApi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> VeterinerDetay(int id)
        {
            var veteriner = await _baglam.Veterinerler
                .Include(v => v.Klinik)
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .Where(v => v.Id == id)
                .Select(v => new
                {
                    v.Id,
                    v.AdSoyad,
                    v.UzmanlikAlani,
                    v.Biyografi,
                    Klinik = v.Klinik != null ? v.Klinik.Ad : "-",
                    HizmetSayisi = v.VeterinerHizmetler.Count
                })
                .FirstOrDefaultAsync();

            if (veteriner == null)
                return NotFound(new { Mesaj = "Veteriner bulunamadı." });

            return Ok(veteriner);
        }
    }
}