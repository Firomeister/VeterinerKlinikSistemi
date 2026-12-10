using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinikSistemi.Models.Veri
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }
    }
}