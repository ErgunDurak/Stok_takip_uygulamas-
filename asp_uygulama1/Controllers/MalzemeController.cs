using Microsoft.AspNetCore.Mvc;
using BusinnesLayer.Abstract;
using EntityLayer.Concreate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace asp_uygulama1.Controllers
{
    [Authorize]
    public class MalzemeController : Controller
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IBolumService _bolumService;
        private readonly IStokService _stokService;

        public MalzemeController(IMalzemeService malzemeService, IBolumService bolumService, IStokService stokService)
        {
            _malzemeService = malzemeService;
            _bolumService = bolumService;
            _stokService = stokService;
        }

        public IActionResult Index()
        {
            var values = _malzemeService.TGetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult MalzemeEkle()
        {
            List<SelectListItem> bolumler = (from x in _bolumService.TGetList()
                                            select new SelectListItem
                                            {
                                                Text = x.BolumAdi,
                                                Value = x.BolumId.ToString()
                                            }).ToList();
            ViewBag.Bolumler = bolumler;
            return View();
        }

        [HttpPost]
        public IActionResult MalzemeEkle(Malzeme p, List<int> BolumIds)
        {
            // EĞER AYNI İSİMDE MALZEME ZATEN VARSA YENİSİNİ OLUŞTURMA:
            var mevcutMalzeme = _malzemeService.TGetList()
                .FirstOrDefault(x => x.MalzemeAdi.Trim().ToLower() == p.MalzemeAdi.Trim().ToLower());

            int malzemeId;

            if (mevcutMalzeme != null)
            {
                // Varsa onun ID'sini kullanıyoruz
                malzemeId = mevcutMalzeme.MalzemeId;
            }
            else
            {
                // Yoksa yeni oluşturup ID'sini alıyoruz
                if (string.IsNullOrEmpty(p.Birim)) { p.Birim = "Adet"; }
                if (string.IsNullOrEmpty(p.Aciklama)) { p.Aciklama = "Tanım Yapıldı"; }
                _malzemeService.TAdd(p);
                malzemeId = p.MalzemeId;
            }
            
            // SADECE MERKEZ AMBAR İÇİN STOK KAYDI OLUŞTURUYORUZ (Kirliliği önlemek için)
            // Diğer bölümler için kayıt, ancak ambar malzeme gönderdiği anda otomatik oluşacak.
            var merkezAmbar = _bolumService.TGetList().FirstOrDefault(x => 
                x.BolumAdi.Trim().Equals("Merkez Ambar", StringComparison.OrdinalIgnoreCase) || 
                x.BolumAdi.Trim().Equals("MerkezAmbar", StringComparison.OrdinalIgnoreCase));

            if (merkezAmbar != null)
            {
                var merkezStok = _stokService.TGetList()
                    .FirstOrDefault(x => x.BolumId == merkezAmbar.BolumId && x.MalzemeId == malzemeId);
                
                if (merkezStok == null)
                {
                    _stokService.TAdd(new Stok
                    {
                        MalzemeId = malzemeId,
                        BolumId = merkezAmbar.BolumId,
                        Miktar = 0
                    });
                }
            }

            return RedirectToAction("Index");
        }
    }
}
