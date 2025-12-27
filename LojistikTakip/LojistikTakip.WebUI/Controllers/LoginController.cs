using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LojistikTakip.WebUI.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        
        [HttpGet]
        public IActionResult Index()
        {
            using (var c = new Context())
    {
        if (!c.Admins.Any()) // Hiç admin yoksa
        {
            c.Admins.Add(new Admin
            {
                KullaniciAdi = "admin",
                Sifre = "1234",
                AdSoyad = "Yönetici"
            });
            c.SaveChanges();
        }
    }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(Admin p)
        {
            Context c = new Context();
            var datavalue = c.Admins.FirstOrDefault(x => x.KullaniciAdi == p.KullaniciAdi && x.Sifre == p.Sifre);
            if (datavalue != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name,p.KullaniciAdi)
                };
                var useridentity = new ClaimsIdentity(claims, "Login");
                ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);
                await HttpContext.SignInAsync(principal);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Hata = "Kullanıcı Adı veya Sifre Yanlış";

            return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> CikisYap()
        {
            // Çıkış yap (Çerezi sil)
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Login");
        }
    }

}