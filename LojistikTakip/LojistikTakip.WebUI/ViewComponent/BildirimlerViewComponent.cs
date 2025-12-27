using Microsoft.AspNetCore.Mvc;
using LojistikTakip.BusinessLayer.Abstract;
using System.Linq;

namespace LojistikTakip.WebUI.ViewComponents
{
    public class BildirimlerViewComponent : ViewComponent
    {
        private readonly IAracService _aracService;

        public BildirimlerViewComponent(IAracService aracService)
        {
            _aracService = aracService;
        }

        public IViewComponentResult Invoke()
        {
            // 1. Tüm araçları çek
            var tumAraclar = _aracService.TGetList();

            // 2. Sadece SORUNLU olanları filtrele
            // (Normal olmayanları ve boş olmayanları al)
            var sorunluAraclar = tumAraclar.Where(x => 
                !string.IsNullOrEmpty(x.Durum) && 
                x.Durum != "Normal" &&
                x.Durum != "0" // O sıfır hatasını da eledik
            ).ToList();

            // 3. Listeyi Zile gönder
            return View(sorunluAraclar);
        }
    }
}