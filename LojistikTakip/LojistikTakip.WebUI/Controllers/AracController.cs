using Microsoft.AspNetCore.Mvc;
using LojistikTakip.BusinessLayer.Abstract; // Servisler için
using LojistikTakip.EntityLayer.Concrete;   // Arac sınıfı için
using System; // DateTime için

namespace LojistikTakip.WebUI.Controllers
{
    public class AracController : Controller
    {
        // 👇 İŞTE EKSİK OLAN KISIM BURASIYDI (Dependency Injection)
        private readonly IAracService _aracService;

        public AracController(IAracService aracService)
        {
            _aracService = aracService;
        }
        // 👆

        // 1. LİSTELEME SAYFASI
        public IActionResult Index()
        {
            var values = _aracService.TGetList();
            return View(values);
        }

        // 2. YENİ ARAÇ EKLEME (Sayfayı Getir)
        [HttpGet]
        public IActionResult YeniAracEkle()
        {
            return View();
        }

        // 2. YENİ ARAÇ EKLEME (Kaydet)
        [HttpPost]
        public IActionResult YeniAracEkle(Arac p)
        {
            // Varsayılan değerler
            p.Durum = "Normal";
            _aracService.TAdd(p);
            return RedirectToAction("Index");
        }

        // 3. SİLME İŞLEMİ
        public IActionResult AracSil(int id)
        {
            var value = _aracService.TGetByID(id);
            _aracService.TDelete(value);
            return RedirectToAction("Index");
        }

        // 4. GÜNCELLEME (Sayfayı Getir)
        [HttpGet]
        public IActionResult AracGuncelle(int id)
        {
            var value = _aracService.TGetByID(id);
            return View(value);
        }

        // 4. GÜNCELLEME (Kaydet)
        [HttpPost]
        public IActionResult AracGuncelle(Arac p)
        {
            _aracService.TUpdate(p);
            return RedirectToAction("Index");
        }

        // ⭐ 5. YENİ EKLENEN ÖZELLİK: DURUMU SIFIRLA (ÇÖZÜLDÜ BUTONU)
        [HttpGet]
        public IActionResult DurumuSifirla(int id)
        {
            var arac = _aracService.TGetByID(id);
            
            // Hatalı yazımları (Arzıa vs.) ve arızaları temizle, Normale çevir
            arac.Durum = "Normal"; 
            arac.SonMesaj = "Sorun Giderildi - " + DateTime.Now.ToShortTimeString(); 

            _aracService.TUpdate(arac);

            return RedirectToAction("Index");
        }
    }
}