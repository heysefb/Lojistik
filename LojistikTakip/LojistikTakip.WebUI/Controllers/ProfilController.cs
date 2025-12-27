using System.Linq;
using Microsoft.AspNetCore.Authorization;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace LojistikTakip.WebUI.Controllers
{
    [Authorize]
    public class ProfilController : Controller
    {
        public IActionResult Index()
        {
            var kullaniciadi=User.Identity.Name;
            Context c = new Context();
            var degerler = c.Admins.FirstOrDefault(x => x.KullaniciAdi == kullaniciadi);
            return View(degerler);
        }
        [HttpPost]
        public IActionResult Index(Admin p)
        {
            Context c = new Context();
            var kullanici=c.Admins.Find(p.AdminID);
            kullanici.KullaniciAdi=p.KullaniciAdi;
            kullanici.Sifre=p.Sifre;
            kullanici.AdSoyad=p.AdSoyad;
            c.SaveChanges();
            return RedirectToAction("Index","Login");
        }
    }
}