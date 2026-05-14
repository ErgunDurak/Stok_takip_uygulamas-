using Microsoft.AspNetCore.Mvc;
using BusinnesLayer.Abstract;
using EntityLayer.Concreate;

using Microsoft.AspNetCore.Authorization;

namespace asp_uygulama1.Controllers
{
    [Authorize] //KULLANICI GİRİŞİ YAPILDIYSA EĞER 
    public class BolumController : Controller
    {
        private readonly IBolumService _bolumService;

        public BolumController(IBolumService bolumService)
        {
            _bolumService = bolumService;
        }

        public IActionResult Index()
        {
            var values = _bolumService.TGetList();

            // Sadece Admin Merkez Ambar'ı Bölümler listesinde görebilir
            if (!User.IsInRole("Admin"))
            {
                values = values.Where(x => x.BolumAdi != "Merkez Ambar").ToList();
            }

            return View(values);
        }

        [HttpGet]
        public IActionResult BolumEkle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult BolumEkle(Bolum p)
        {
            // Eğer açıklama boş gelirse veritabanı hatası almamak için boş string atıyoruz
            if (p.BolumAciklama == null)
            {
                p.BolumAciklama = ""; 
            }

            _bolumService.TAdd(p);
            return RedirectToAction("Index");//sidebar kısmındaki butonlara basdığımızda 
            //index sayfasına yönlendirir
        }
    }
}
