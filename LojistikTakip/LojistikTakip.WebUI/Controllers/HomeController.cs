using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LojistikTakip.WebUI.Models;
using LojistikTakip.BusinessLayer.Concrete;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.DataAccessLayer.EntityFramework;
using LojistikTakip.BusinessLayer.Abstract; // <-- BU SATIR EKLENDİ (Servisler için)
using Microsoft.AspNetCore.Authorization;

namespace LojistikTakip.WebUI.Controllers;

[Authorize]
public class HomeController : Controller
{
    // DİĞER MANAGER'LAR (Bunlar şimdilik eski usül kalsın, sonra düzeltiriz)
    TasimaManager tm = new TasimaManager(new EfTasimaDal());
    MusteriManager mm = new MusteriManager(new EfMusteriDal());
    SoforManager sm = new SoforManager(new EfSoforDal());

    private readonly ILogger<HomeController> _logger;
    private readonly IAracService _aracService; // Arac işlerini bu yapacak

    // Constructor (Dependency Injection)
    public HomeController(ILogger<HomeController> logger, IAracService aracService)
    {
        _logger = logger;
        _aracService = aracService;
    }

    public IActionResult Index()
    {
        // ARTIK "am" YOK, "_aracService" VAR
        ViewBag.ToplamArac = _aracService.TGetList().Count(); 
        
        ViewBag.ToplamTasima = tm.TGetList().Count();
        ViewBag.ToplamMusteri = mm.TGetList().Count();
        ViewBag.ToplamSofor = sm.TGetList().Count();

        // Müsait Şoför Sayısı
        ViewBag.MusaitSofor = sm.TGetList().Where(x => x.MusaitMi == true).Count();
        
        // Yoldaki Yük Sayısı
        ViewBag.YoldakiYuk = tm.TGetList().Where(x => x.IslemDurumu == "Yolda").Count();
        
        // Ciro Hesabı
        ViewBag.Ciro = tm.TGetList().Sum(x => x.Fiyat - x.Masraflar);

        // --- HARİTA İÇİN VERİ HAZIRLIĞI ---
        
        // 1. Tüm araçları servisten çek
        var tumAraclar = _aracService.TGetList();

        // 2. Sadece koordinatı olan (boş olmayan) araçları filtrele
        var haritadakiAraclar = tumAraclar
                                .Where(x => !string.IsNullOrEmpty(x.Enlem) && 
                                            !string.IsNullOrEmpty(x.Boylam))
                                .ToList();

        // 3. Veriyi View'e gönder (ViewBag'ler de yanında otomatik gider)
        return View(haritadakiAraclar);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}