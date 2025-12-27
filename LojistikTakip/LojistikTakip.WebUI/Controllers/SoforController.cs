using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;

using System.Linq;

namespace LojistikTakip.WebUI.Controllers
{
    [Authorize]
    public class SoforController : Controller
    {
        private readonly ISoforService _soforService;
        private readonly IAracService _aracService;
        public SoforController(ISoforService soforService, IAracService aracService)
        {
            _aracService = aracService;
            _soforService = soforService;
        }
        public IActionResult Index(string filtre = "")
        {
            var values = _soforService.TGetSoforListWithArac();
            if (filtre == "Musait")
            {
                // Listeyi süzüyoruz: Sadece MusaitMi değeri 'true' olanlar kalsın
                values = values.Where(x => x.MusaitMi == true).ToList();
            }

            return View(values);
        }
         [HttpGet]
        public IActionResult SoforGetir(int id)
        {
            var values = _soforService.TGetByID(id);
            return View(values);
        }
        [HttpGet]
        public IActionResult SoforEkle()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SoforEkle(Sofor p)
        {
            p.MusaitMi=true;
            _soforService.TAdd(p);
            return RedirectToAction("Index");
        }
        public IActionResult SoforSil(int id)
        {
            var values = _soforService.TGetByID(id);
            _soforService.TDelete(values);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult SoforGuncelle(int id)
        {
            var soforDegeri=_aracService.TGetByID(id);
List<SelectListItem> aracListesi = (from x in _aracService.TGetList()
                                        select new SelectListItem
                                        {
                                            Text = x.Plaka, // Kullanıcı Plakayı görecek
                                            Value = x.AracId.ToString() // Arka planda ID dönecek
                                        }).ToList();            var values = _soforService.TGetByID(id);
            ViewBag.Araclar = aracListesi;
            return View(values);
        }
        [HttpPost]
        public IActionResult SoforGuncelle(Sofor p)
        {
            _soforService.TUpdate(p);
            return RedirectToAction("Index");
        }

    }
}