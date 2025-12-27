using Microsoft.AspNetCore.Mvc;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.EntityLayer.Concrete;
using System.Globalization;
using System;

namespace LojistikTakip.WebUI.Controllers
{
    // [Route] : Bu adrese nasıl ulaşılacağını belirler.
    // Tarayıcıya: localhost:xxxx/api/SoforApi yazınca buraya gelecek.
    [Route("api/SoforApi")]
    [ApiController]
    public class SoforApiController : ControllerBase
    {
        private readonly Context _context;
        public SoforApiController(Context context)
        {
            _context = context;
        }
        // Şoförden gelen veriyi karşılayan metot (POST İsteği)
        [HttpPost("BildirimGonder")]
        public IActionResult BildirimGonder(Bildirim p)
        {
            using (var c = new Context())
            {
                p.Tarih = DateTime.Now;
                p.OkunduMu = false; // Yeni geldi, henüz okunmadı
                
                c.Bildirims.Add(p);
                c.SaveChanges();
            }

            // Geriye 200 OK (Başarılı) kodu dönüyoruz
            return Ok("Bildirim başarıyla merkeze ulaştı!");
        }
        
        // Bildirimleri listelemek için bir de GET yazalım (Test etmek kolay olsun)
        [HttpGet]
        public IActionResult BildirimleriGetir()
        {
             using (var c = new Context())
            {
                var degerler = c.Bildirims.ToList();
                return Ok(degerler);
            }
        }
        [HttpPost("KonumGuncelle")]
        public IActionResult KonumGuncelle([FromBody] SoforKonumModel gelenVeri)
        {
            // 👇 CASUS KODLAR BAŞLANGIÇ 👇
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("📨 BİR PAKET GELDİ!");
            Console.WriteLine("Plaka: " + gelenVeri.Plaka);
            Console.WriteLine("Mesaj: " + (gelenVeri.Mesaj ?? "YOK (NULL GELDİ!)")); 
            Console.WriteLine("--------------------------------------------------");
            // 👆 CASUS KODLAR BİTİŞ 👆
            // EĞER BURADA PATLARSA "CATCH" BLOĞUNA DÜŞECEK
            try
            {
                // 1. Veri kontrolü
                if (gelenVeri == null) return BadRequest("Gelen veri boş (NULL). JSON formatı bozuk olabilir.");

                // 2. Context'i manuel açalım (Garanti Yöntem)
                using (var c = new Context())
                {
                    var arac = c.Aracs.FirstOrDefault(x => x.Plaka == gelenVeri.Plaka);
arac.Enlem = gelenVeri.Enlem;
                    arac.Boylam = gelenVeri.Boylam;
                    
                    // Şoförün mesajını her türlü kaydet
                    arac.SonMesaj = gelenVeri.Mesaj;

                    // 2. 🧠 GÜÇLENDİRİLMİŞ YAPAY ZEKA MANTIĞI
                    string aiYaniti = "Durum Normal";
                    
                    // Önce veritabanındaki eski durumu koruyalım (Hemen Normal yapmayalım)
                    // Eğer durum boşsa "Normal" olsun.
                    if(string.IsNullOrEmpty(arac.Durum)) arac.Durum = "Normal";

                    if (!string.IsNullOrEmpty(gelenVeri.Mesaj))
                    {
                        // Mesajı al, sağını solunu temizle, küçük harfe çevir
                        string gelenMesaj = gelenVeri.Mesaj.Trim().ToLower(new CultureInfo("tr-TR"));
                        
                        Console.WriteLine("YAPAY ZEKA İNCELİYOR: " + gelenMesaj); // Terminalde görelim

                        // 🚨 ARIZA KELİMELERİ (Daha geniş kapsamlı)
                        if (gelenMesaj.Contains("lastik") || 
                            gelenMesaj.Contains("patla") || 
                            gelenMesaj.Contains("teker") ||
                            gelenMesaj.Contains("sön"))
                        {
                            aiYaniti = "⚠️ DİKKAT: Lastik Arızası Algılandı!";
                            arac.Durum = "Arıza";
                            Console.WriteLine("KARAR: ARIZA (Lastik)");
                        }
                        // 🔥 KRİTİK KELİMELER
                        else if (gelenMesaj.Contains("motor") || 
                                 gelenMesaj.Contains("duman") || 
                                 gelenMesaj.Contains("su") || 
                                 gelenMesaj.Contains("yağ") ||
                                 gelenMesaj.Contains("hararet"))
                        {
                            aiYaniti = "🚨 ACİL: Motor/Mekanik Arıza!";
                            arac.Durum = "Kritik";
                            Console.WriteLine("KARAR: KRİTİK (Motor)");
                        }
                        // 🚑 KAZA KELİMELERİ
                        else if (gelenMesaj.Contains("kaza") || 
                                 gelenMesaj.Contains("çarptı") || 
                                 gelenMesaj.Contains("vurdu") || 
                                 gelenMesaj.Contains("yaralı"))
                        {
                            aiYaniti = "🆘 ACİL DURUM: KAZA TESPİT EDİLDİ!";
                            arac.Durum = "Kaza";
                            Console.WriteLine("KARAR: KAZA");
                        }
                        else
                        {
                            // Eğer tehlikeli bir kelime yoksa ve mesaj geldiyse "Normal" diyebiliriz
                            // VEYA sadece bilgi veriyordur, durumu bozmayalım.
                            aiYaniti = "✅ Mesajınız Anlaşıldı.";
                            Console.WriteLine("KARAR: TEHLİKE YOK");
                        }
                    }

                    c.SaveChanges(); // Veritabanına Yaz
                    Console.WriteLine("VERİTABANINA KAYDEDİLDİ. YENİ DURUM: " + arac.Durum);
                    
                    return Ok(aiYaniti);
                }
            }
            catch (Exception ex)
            {
                // İŞTE BURASI! Hatayı gizleme, bana söyle!
                // Hem ana hatayı hem de iç hatayı (InnerException) yazdırıyoruz.
                return BadRequest("SUNUCUDA HATA ÇIKTI: " + ex.Message + " || DETAY: " + ex.InnerException?.Message);
            }
        }
    }

    public class SoforKonumModel
    {
        public string Plaka { get; set; }
        public string Enlem { get; set; }
        public string Boylam { get; set; }
        public string? Mesaj {get; set;}
    }
}