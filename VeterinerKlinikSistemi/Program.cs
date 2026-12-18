using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models.Varliklar;
using VeterinerKlinikSistemi.Models.Veri;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı Bağlantısı (SQLite)
var baglantiDizesi = builder.Configuration.GetConnectionString("VarsayilanBaglanti")
    ?? throw new InvalidOperationException("'VarsayilanBaglanti' bulunamadı.");

builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlite(baglantiDizesi));

// ASP.NET Core Identity ve Rol Yapılandırması ("sau" şifresine izin verecek şekilde)
builder.Services.AddIdentity<UygulamaKullanicisi, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<UygulamaDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/GirisYap";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";
});

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<VeterinerKlinikSistemi.Models.Servisler.VeterinerServisi>();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

// Başlangıç verilerini (Roller ve Admin hesabı) veritabanına ekle
using (var kapsam = app.Services.CreateScope())
{
    var servisler = kapsam.ServiceProvider;
    await VeritabaniBaslatici.BaslatAsync(servisler);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Kimlik doğrulama (Authorization'dan önce olmalı)
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapMcp("/mcp");

app.Run();