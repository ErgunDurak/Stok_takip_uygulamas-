using Microsoft.AspNetCore.Mvc;
using BusinnesLayer.Abstract;
using EntityLayer.Concreate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace asp_uygulama1.Controllers
{
    [Authorize]
    public class StokController : Controller
    {
        private readonly IStokService _stokService;
        private readonly IMalzemeService _malzemeService;
        private readonly IBolumService _bolumService;

        public StokController(IStokService stokService, IMalzemeService malzemeService, IBolumService bolumService)
        {
            _stokService = stokService;
            _malzemeService = malzemeService;
            _bolumService = bolumService;
        }

        public IActionResult Index(int? id)
        {
            // 1. "Merkez Ambar" birimini bul
            var merkezAmbar = _bolumService.TGetList().FirstOrDefault(x => x.BolumAdi == "Merkez Ambar");
            if (merkezAmbar == null)
            {
                merkezAmbar = new Bolum { BolumAdi = "Merkez Ambar", BolumAciklama = "Genel stok yönetim merkezi" };
                _bolumService.TAdd(merkezAmbar);
            }

            int targetBolumId = id ?? merkezAmbar.BolumId;
            var targetBolum = _bolumService.TGetById(targetBolumId);
            
            ViewBag.BolumAdi = targetBolum?.BolumAdi ?? "Bilinmeyen Bölüm";
            ViewBag.IsMerkezAmbar = (targetBolumId == merkezAmbar.BolumId);
            ViewBag.TargetBolumId = targetBolumId; // GÜVENLİ ID AKTARIMI

            // 2. Sadece ilgili birimin stoğunu getir ve aynı malzemeden birden fazla kayıt varsa grupla
            var tumStoklar = _stokService.TGetList().Where(x => x.BolumId == targetBolumId).ToList();

            // Aynı malzemeden mükerrer kayıtları birleştir
            var stokListesi = tumStoklar
                .GroupBy(x => x.MalzemeId)
                .Select(g => new Stok
                {
                    StokId = g.First().StokId,
                    MalzemeId = g.Key,
                    BolumId = targetBolumId,
                    Miktar = g.Sum(x => x.Miktar),
                    Malzeme = g.First().Malzeme,
                    Bolum = g.First().Bolum
                })
                .ToList();

            return View(stokListesi);//veri tabanından gelen verileri viewe aktarıp index sayfasında listeleme işini yap
        }

        [HttpGet]
        public IActionResult StokEkle()
        {
            // 1. Malzeme listesini hazırla
            List<SelectListItem> malzemeler = (from x in _malzemeService.TGetList()
                                             select new SelectListItem
                                             {
                                                 Text = x.MalzemeAdi,
                                                 Value = x.MalzemeId.ToString()
                                             }).ToList();
            
            // 2. "Merkez Ambar" bölümünü bul veya yoksa oluştur
            var merkezAmbar = _bolumService.TGetList().FirstOrDefault(x => x.BolumAdi == "Merkez Ambar");
            if (merkezAmbar == null)
            {
                merkezAmbar = new Bolum { BolumAdi = "Merkez Ambar", BolumAciklama = "Genel stok yönetim merkezi" };
                _bolumService.TAdd(merkezAmbar);
                // ID'yi tazelemek için tekrar çekebiliriz ya da TAdd sonrası objede güncellenir
            }

            ViewBag.m = malzemeler;
            ViewBag.MerkezAmbarId = merkezAmbar.BolumId;
            return View();
        }

        [HttpPost]
        public IActionResult StokEkle(Stok p)
        {
            // Eğer gelen p.BolumId boş ise (ki arayüzden kaldırdık), varsayılan olarak Merkez Ambar'ı kullan
            if (p.BolumId == 0)
            {
                var merkezAmbar = _bolumService.TGetList().FirstOrDefault(x => x.BolumAdi == "Merkez Ambar");
                if (merkezAmbar != null) p.BolumId = merkezAmbar.BolumId;
            }

            var mevcutStok = _stokService.TGetList()
                .FirstOrDefault(x => x.BolumId == p.BolumId && x.MalzemeId == p.MalzemeId);

            if (mevcutStok != null)
            {
                mevcutStok.Miktar += p.Miktar;
                _stokService.TUpdate(mevcutStok);
            }
            else
            {
                _stokService.TAdd(p);
            }

            return RedirectToAction("Index");
        }

        public IActionResult KritikStok()
        {
            // Tüm bölümlerdeki kritik seviyedeki (miktarı 5 ve altı) stokları getir
            var kritikListesi = _stokService.TGetList().Where(x => x.Miktar < 5).ToList();
            return View(kritikListesi);
        }
    }
}
