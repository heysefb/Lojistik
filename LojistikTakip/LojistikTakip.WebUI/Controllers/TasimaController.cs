using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using ClosedXML.Excel;
using System.IO;

namespace LojistikTakip.WebUI.Controllers
{
    [Authorize]
    public class TasimaController : Controller
    {
        private readonly ITasimaService _tasimaService;
        private readonly IMusteriService _musteriService; // Hatayı çözen satır
        private readonly ISoforService _soforService;
        public TasimaController(ITasimaService tasimaService, IMusteriService musteriService, ISoforService soforService)
        {
            _tasimaService = tasimaService;
            _musteriService = musteriService;
            _soforService = soforService;
        }
        public IActionResult Index(string filtre="" )
        {

            var values =_tasimaService.TGetListWithDetaylar();
            if (!string.IsNullOrEmpty(filtre))
    {
        // Listeyi sadece o duruma sahip olanlara göre daralt
        values = values.Where(x => x.IslemDurumu == filtre).ToList();
    }
            ViewBag.Ciro = _tasimaService.TGetList().Sum(x => x.Fiyat - x.Masraflar);
            return View(values);
        }
        [HttpGet]
        public IActionResult TasimaEkle(int id)
        {
            List<SelectListItem> musteriListesi = _musteriService.TGetList()
                .Select(x => new SelectListItem
                {
                    Text = x.AdUnvan, // Eğer hata verirse burayı x.Ad yap
                    Value = x.MusteriID.ToString()
                }).ToList();

            ViewBag.Musteriler = musteriListesi;

            // --- 2. ŞOFÖRLERİ ÇEKİYORUZ ---
            List<SelectListItem> soforListesi = _soforService.TGetList()
                .Select(x => new SelectListItem
                {
                    Text = x.Ad + " " + x.Soyad,
                    Value = x.SoforID.ToString()
                }).ToList();

            ViewBag.Soforler = soforListesi;

            return View();
            
        }
        [HttpPost]
        public IActionResult TasimaEkle(Tasima p)
        {
            p.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            p.IslemDurumu="Bekliyor";
            _tasimaService.TAdd(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult TasimaGuncelle(int id)
        {
            var value = _tasimaService.TGetByID(id);

            // --- Müşterileri Dropdown'a Doldur ---
            List<SelectListItem> musteriListesi = (from x in _musteriService.TGetList()
                                                   select new SelectListItem
                                                   {
                                                       Text = x.AdUnvan, // İsimlere dikkat (MusteriAd / Ad)
                                                       Value = x.MusteriID.ToString()
                                                   }).ToList();
            ViewBag.Musteriler = musteriListesi;

            // --- Şoförleri Dropdown'a Doldur ---
            List<SelectListItem> soforListesi = (from x in _soforService.TGetList()
                                                 select new SelectListItem
                                                 {
                                                     Text = x.Ad + " " + x.Soyad,
                                                     Value = x.SoforID.ToString()
                                                 }).ToList();
            ViewBag.Soforler = soforListesi;

            // --- Durumları Dropdown'a Doldur ---
            List<SelectListItem> durumlar = new List<SelectListItem>
            {
                new SelectListItem { Text = "Yük Bekliyor", Value = "Bekliyor" },
                new SelectListItem { Text = "Yola Çıktı", Value = "Yolda" },
                new SelectListItem { Text = "Teslim Edildi", Value = "Teslim Edildi" },
                new SelectListItem { Text = "İptal", Value = "İptal" }
            };
            ViewBag.Durumlar = durumlar;

            return View(value);
        }
        [HttpPost]
        public IActionResult TasimaGuncelle(Tasima p)
        {
            if(p.Tarih == DateTime.MinValue) 
            {
                p.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            }
            _tasimaService.TUpdate(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult TasimaSil(int id)
        {
            var values = _tasimaService.TGetByID(id);
            _tasimaService.TDelete(values);
            return RedirectToAction("Index");
        }
      public IActionResult ExcelExport()
{
    // 1. Veriyi Detaylarıyla (Müşteri ve Şoför Dahil) Çek
    var tasimalar = _tasimaService.TGetListWithDetaylar();

    // 2. Excel Dosyasını Oluştur
    using (var workbook = new XLWorkbook())
    {
        var worksheet = workbook.Worksheets.Add("Tasima Listesi");

        // --- BAŞLIKLAR (Sütun İsimleri) ---
        worksheet.Cell(1, 1).Value = "ID";
        worksheet.Cell(1, 2).Value = "Yük Tanımı";
        worksheet.Cell(1, 3).Value = "Müşteri";
        worksheet.Cell(1, 4).Value = "Şoför";
        worksheet.Cell(1, 5).Value = "Masraflar";
        worksheet.Cell(1, 6).Value = "Başlangıç";
        worksheet.Cell(1, 7).Value = "Bitiş";
        worksheet.Cell(1, 8).Value = "Ağırlık (kg)";
        worksheet.Cell(1, 9).Value = "Tarih";
        worksheet.Cell(1, 10).Value = "Fiyat";
        worksheet.Cell(1, 11).Value = "Durum";

        // Başlıkları kalın yapalım (Makyaj)
        var baslikSatiri = worksheet.Row(1);
        baslikSatiri.Style.Font.Bold = true;

        // --- SATIRLARI DOLDURMA ---
        int rowCount = 2; // 1. satır başlık olduğu için 2'den başlıyoruz
        foreach (var item in tasimalar)
        {
            worksheet.Cell(rowCount, 1).Value = item.TasimaID;
            worksheet.Cell(rowCount, 2).Value = item.YukTanim;
            
            // Müşteri boş gelebilir mi kontrolü
            worksheet.Cell(rowCount, 3).Value = item.Musteri != null ? item.Musteri.AdUnvan : "Müşteri Silinmiş";
            
            // Şoför boş gelebilir mi kontrolü (Sen int? SoforID yapmışsın, null olabilir)
            worksheet.Cell(rowCount, 4).Value = item.Sofor != null ? (item.Sofor.Ad + " " + item.Sofor.Soyad) : "Atanmadı";
            worksheet.Cell(rowCount, 5).Value = item.Masraflar; 

            worksheet.Cell(rowCount, 6).Value = item.BaslangicNoktasi; // Senin kodundaki isim
            worksheet.Cell(rowCount, 7).Value = item.BitisNoktasi;     // Senin kodundaki isim
            worksheet.Cell(rowCount, 8).Value = item.Agirlik;
            worksheet.Cell(rowCount, 9).Value = item.Tarih.ToShortDateString();
            worksheet.Cell(rowCount, 10).Value = item.Fiyat;
            worksheet.Cell(rowCount, 11).Value = item.IslemDurumu;

            rowCount++;
        }

        // Sütun genişliklerini içeriğe göre otomatik ayarla
        worksheet.Columns().AdjustToContents();

        // --- DOSYAYI İNDİRME ---
        using (var stream = new MemoryStream())
        {
            workbook.SaveAs(stream);
            var content = stream.ToArray();
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TasimaListesi.xlsx");
        }
    }
}
    }
}