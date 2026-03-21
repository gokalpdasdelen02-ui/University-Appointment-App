using RandevuSistemi.Web.Data;
using RandevuSistemi.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using RandevuSistemi.Web.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

// =========================================================
// ⚡ OTOMATİK KURULUM: VERİTABANI, ADMIN VE HOCA
// =========================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated(); // Veritabanını oluştur

        // 1. ADMIN Ekle
        if (!context.Admins.Any(x => x.Email == "admin@test.com"))
        {
            context.Admins.Add(new Admin
            {
                Email = "admin@test.com",
                // 👇 BURASI KRİTİK: Hasher.Do("123") OLMALI
                Sifre = Hasher.Do("123"),
                AdSoyad = "Sistem Yöneticisi"
            });
            context.SaveChanges();
            Console.WriteLine("✅ ADMIN OLUŞTURULDU: admin@test.com");
        }

        // 2. HOCA (AKADEMİSYEN) Ekle (Eğer yoksa)
        if (!context.Academicians.Any(x => x.Email == "hoca@test.com"))
        {
            context.Academicians.Add(new Academician
            {
                Ad = "Örnek Hoca",
                Unvan = "Prof. Dr.",
                Bolum = "Bilgisayar Müh.",
                Email = "hoca@test.com",
                Sifre = Hasher.Do("123") // 🔒 ŞİFRELENDİ
            });
            context.SaveChanges();
            Console.WriteLine("✅ HOCA OLUŞTURULDU: hoca@test.com");
        }


        // 3. Resim Klasörünü Oluştur
        var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/profiles");
        if (!Directory.Exists(klasorYolu)) Directory.CreateDirectory(klasorYolu);
    }
    catch (Exception ex)
    {
        Console.WriteLine("⚠️ Hata: " + ex.Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();