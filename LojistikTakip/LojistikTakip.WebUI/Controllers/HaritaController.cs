using Microsoft.AspNetCore.Mvc;
using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.DataAccessLayer.Concrete;
using System.Linq;
using System.Security.Cryptography;

namespace LojistikTakip.WebUI.Controllers
{
    public class HaritaController : Controller
    {
        private readonly IAracService c;
        public HaritaController(IAracService aracService)
        {
            c = aracService;
        }
        [Route("Harita")]
        public IActionResult Index()
        {
            var tumAraclar=c.TGetList();
            var doluAraclar=tumAraclar.Where(x=>!string.IsNullOrEmpty(x.Enlem)
            && !string.IsNullOrEmpty(x.Boylam)).ToList();
            return View(doluAraclar);
        }
    }
}