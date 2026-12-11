using Microsoft.AspNetCore.Identity;
using VeterinerKlinikSistemi.Models.Varliklar;

namespace VeterinerKlinikSistemi.Models.Veri
{
    public static class VeritabaniBaslatici
    {
        public static async Task BaslatAsync(IServiceProvider servisSaglayici)
        {
            var rolYoneticisi = servisSaglayici.GetRequiredService<RoleManager<IdentityRole>>();
            var kullaniciYoneticisi = servisSaglayici.GetRequiredService<UserManager<UygulamaKullanicisi>>();

            string[] roller = { "Admin", "Veteriner", "Uye" };

            foreach (var rol in roller)
            {
                if (!await rolYoneticisi.RoleExistsAsync(rol))
                {
                    await rolYoneticisi.CreateAsync(new IdentityRole(rol));
                }
            }

            // Ödevde zorunlu tutulan Admin hesabı (Küçük harf: b241210102@sakarya.edu.tr / Şifre: sau)
            string adminEposta = "b241210102@sakarya.edu.tr";
            var adminKullanici = await kullaniciYoneticisi.FindByEmailAsync(adminEposta);

            if (adminKullanici == null)
            {
                var yeniAdmin = new UygulamaKullanicisi
                {
                    UserName = adminEposta,
                    Email = adminEposta,
                    AdSoyad = "Sistem Yöneticisi (Fırat Usta)",
                    EmailConfirmed = true
                };

                var sonuc = await kullaniciYoneticisi.CreateAsync(yeniAdmin, "sau");
                if (sonuc.Succeeded)
                {
                    await kullaniciYoneticisi.AddToRoleAsync(yeniAdmin, "Admin");
                }
            }
        }
    }
}