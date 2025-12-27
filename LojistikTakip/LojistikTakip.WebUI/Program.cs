using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.BusinessLayer.Concrete;
using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.DataAccessLayer.EntityFramework;
using LojistikTakip.DataAccessLayer.Concrete;
using Microsoft.EntityFrameworkCore; // Context için gerekebilir

var builder = WebApplication.CreateBuilder(args);

// Context ve Servisleri WebUI projesine de tanıtıyoruz:
builder.Services.AddDbContext<Context>();
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(x =>
    {
        x.LoginPath = "/Login/Index"; // Giriş yapmamış kişi buraya gönderilsin
    });

builder.Services.AddControllersWithViews(); // MVC olduğu için bu önemli

// --- BAĞIMLILIKLAR (API'dekinin Aynısı) ---
builder.Services.AddScoped<IAracService, AracManager>();
builder.Services.AddScoped<IAracDal, EfAracDal>();
builder.Services.AddScoped<ISoforService, SoforManager>();
builder.Services.AddScoped<ISoforDal, EfSoforDal>();
builder.Services.AddScoped<IMusteriService, MusteriManager>();
builder.Services.AddScoped<IMusteriDal, EfMusteriDal>();
builder.Services.AddScoped<ITasimaService, TasimaManager>();
builder.Services.AddScoped<ITasimaDal, EfTasimaDal>();
// -------------------------------------------

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication(); // <-- BUNU EKLE (Kimlik Kontrolü)
app.UseAuthorization();  // (Yetki Kontrolü)

// MVC Rotası (WebUI'ın açılması için bu kısım API'den farklıdır)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();