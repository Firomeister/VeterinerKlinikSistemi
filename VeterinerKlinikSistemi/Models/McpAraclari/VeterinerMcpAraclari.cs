using ModelContextProtocol.Server;
using System.ComponentModel;
using VeterinerKlinikSistemi.Models.Servisler;

namespace VeterinerKlinikSistemi.Models.McpAraclari
{
    [McpServerToolType]
    public class VeterinerMcpAraclari
    {
        private readonly VeterinerServisi _servis;

        public VeterinerMcpAraclari(VeterinerServisi servis)
        {
            _servis = servis;
        }

        [McpServerTool(Name = "uygun_saatler"), Description("Belirli bir hizmet ve tarih için uygun veteriner hekimleri ve müsaitlik saatlerini listeler.")]
        public async Task<string> UygunSaatler(
            [Description("Hizmet ID")] int hizmetId,
            [Description("Tarih (yyyy-MM-dd formatında)")] string tarih)
        {
            if (!DateTime.TryParse(tarih, out var parsedTarih))
                return "Geçersiz tarih formatı. Örnek: 2026-12-21";

            return await _servis.UygunSaatleriGetirAsync(hizmetId, parsedTarih);
        }

        [McpServerTool(Name = "asi_takvimi"), Description("Evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döndürür.")]
        public async Task<string> AsiTakvimi([Description("Evcil hayvanın adı")] string hayvanAdi)
        {
            return await _servis.AsiTakvimiGetirAsync(hayvanAdi);
        }

        [McpServerTool(Name = "randevu_olustur"), Description("Çakışma kontrolü yaparak Bekliyor durumunda yeni randevu oluşturur.")]
        public async Task<string> RandevuOlustur(
            [Description("Evcil Hayvan ID")] int evcilHayvanId,
            [Description("Veteriner ID")] int veterinerId,
            [Description("Hizmet ID")] int hizmetId,
            [Description("Randevu tarih ve saati (yyyy-MM-dd HH:mm)")] string randevuTarihi)
        {
            if (!DateTime.TryParse(randevuTarihi, out var parsedTarih))
                return "Geçersiz tarih formatı. Örnek: 2026-12-21 10:00";

            return await _servis.RandevuOlusturAsync(evcilHayvanId, veterinerId, hizmetId, parsedTarih);
        }
    }
}