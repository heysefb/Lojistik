using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.EntityLayer.Concrete;

namespace LojistikTakip.WebUI.Controllers
{
    [Authorize]
    public class BildirimController : Controller
    {
        public IActionResult Index()
        {
            using (var context = new Context())
            {
                var values = context.Bildirims.OrderByDescending(x => x.BildirimID).ToList();
                return View(values);
            }
        }
        public IActionResult OkunduIsaretle(int id)
        {
            using (var context = new Context())
            {
                var values = context.Bildirims.Find(id);
                if(values != null)
                {
                    values.OkunduMu = true;
                    context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
        }
        public IActionResult Sil(int id)
        {
            using (var context = new Context())
            {
                var values = context.Bildirims.Find(id);
                if(values != null)
                {
                    context.Bildirims.Remove(values);
                    context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
        }
    }
}