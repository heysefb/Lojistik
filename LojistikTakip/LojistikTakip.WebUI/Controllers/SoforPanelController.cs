using Microsoft.AspNetCore.Mvc;
using LojistikTakip.BusinessLayer.Abstract; // Servislerin olduğu yer
using LojistikTakip.EntityLayer.Concrete;   // Entity'lerin olduğu yer
using System;
using System.Linq; // Listeleme ve sorgu işlemleri için

namespace LojistikTakip.WebUI.Controllers
{
    public class SoforPanelController : Controller
    {
        // 1. ADIM: Servisleri burada tanımlıyoruz (Hata veren yer burasıydı)
        private readonly ITasimaService _tasimaService;
        private readonly IAracService _aracService;

        // 2. ADIM: Constructor (Yapıcı Metot) ile servisleri içeri alıyoruz
        public SoforPanelController(ITasimaService tasimaService, IAracService aracService)
        {
            _tasimaService = tasimaService;
            _aracService = aracService;
        }

        // Sayfayı Gösteren Metot
        public IActionResult Index()
        {
            return View();
        }

        // --- Şoförün Güncelleme Yapacağı Metot (Bunu API olarak da kullanabiliriz) ---
        // Not: Javascript'ten JSON geldiği için [FromBody] kullanabilir veya
        // Form post ediyorsan direkt parametre alabilirsin. 
        // Şimdilik mantığı kuralım:
        
        [HttpPost]
        public IActionResult DurumGuncelle(string plaka, int guncelKm, string durum, string mesaj)
        {
            // 1. Plakaya göre aracı bul
            var arac = _aracService.TGetList().FirstOrDefault(x => x.Plaka == plaka);
            
            if (arac == null)
            {
                return BadRequest("Araç bulunamadı!");
            }
var tumTasimalar = _tasimaService.TGetListWithDetaylar(); 

// 2. Zincirleme Sorgu: Taşıma -> Şoför -> AracId
var aktifTasima = tumTasimalar.FirstOrDefault(x => 
    x.Sofor != null &&                 // Şoförü atanmış olsun (Hata vermemesi için)
    x.Sofor.AracId == arac.AracId &&   // O şoförün aracı, bizim plakasını girdiğimiz araç mı?
    x.IslemDurumu != "Tamamlandı"      // Ve iş henüz bitmemiş mi?
);
            // 3. Aracın KM'sini Güncelle
            arac.Guncelkm = guncelKm;

            // 4. BAKIM KONTROLÜ (Otomatik Zil Sistemi)
            // Eğer (Son Bakım + Bakım Aralığı) <= Şuanki Km ise -> BAKIM ZAMANI!
            if ((arac.SonBakimkm + arac.BakimArasi) <= arac.Guncelkm)
            {
                // Veritabanında "Durum" alanı string ise:
                arac.Durum = "Kritik - Bakım Gerekli"; 
            }
            else 
            {
                // Bakım yoksa bile şoförün seçtiği durumu yazalım (Yolda, Beklemede vs.)
                // Ama kritik durum varsa onu ezmeyelim.
                if(!arac.Durum.Contains("Kritik"))
                {
                    arac.Durum = "Aktif - " + durum;
                }
            }

            // 5. Taşıma Bilgilerini Güncelle (Eğer aktif bir yük varsa)
            if (aktifTasima != null)
            {
                if(durum == "YUK_ALINDI") 
                {
                    aktifTasima.IslemDurumu = "Yükleme Yapıldı";
                    // Entity'de tarih alanı varsa: aktifTasima.YuklemeTarihi = DateTime.Now;
                }
                else if(durum == "YOLDA") 
                {
                    aktifTasima.IslemDurumu = "Yolda";
                }
                else if(durum == "TESLIM_EDILDI") 
                {
                    aktifTasima.IslemDurumu = "Tamamlandı";
                }
                
                // Mesaj varsa taşıma açıklamasına ekle
                

                _tasimaService.TUpdate(aktifTasima);
            }

            // 6. Aracı Kaydet
            _aracService.TUpdate(arac);

            return Ok("Bilgiler başarıyla güncellendi.");
        }
    }
}