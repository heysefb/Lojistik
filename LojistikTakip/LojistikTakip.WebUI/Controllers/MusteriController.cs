using Microsoft.AspNetCore.Mvc;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace LojistikTakip.WebUI.Controllers
{
    [Authorize]
    public class MusteriController : Controller
    {
        private readonly IMusteriService _musteriService;
        public MusteriController(IMusteriService musteriService)
        {
            _musteriService = musteriService;
        }
        public IActionResult Index()
        {
            var values = _musteriService.TGetList();
            return View(values);
        }
        [HttpGet]
        public IActionResult MusteriGetir(int id)
        {
            var values = _musteriService.TGetByID(id);
            return View(values);
        }
        [HttpGet]
        public IActionResult MusteriEkle()
        {
            return View();
        }
        [HttpPost]
        public IActionResult MusteriEkle(Musteri p)
        {
            _musteriService.TAdd(p);
            return RedirectToAction("Index");
        }
        public IActionResult MusteriSil(int id)
        {
            var values = _musteriService.TGetByID(id);
            _musteriService.TDelete(values);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult MusteriGuncelle(int id)
        {
            var values = _musteriService.TGetByID(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult MusteriGuncelle(Musteri p)
        {
            _musteriService.TUpdate(p);
            return RedirectToAction("Index");
        }
    }
}