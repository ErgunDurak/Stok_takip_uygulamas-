using BusinnesLayer.Abstract;
using EntityLayer.Concreate;
using DataAccessLayer.Concreate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace asp_uygulama1.Controllers
{
    public class MalzemeOneriController : Controller
    {
        private readonly IMalzemeOneriService _malzemeOneriService;
        private readonly IBolumService _bolumService;
        private readonly IMalzemeService _malzemeService;
        private readonly IStokService _stokService;

        public MalzemeOneriController(IMalzemeOneriService malzemeOneriService, IBolumService bolumService, IMalzemeService malzemeService, IStokService stokService)
        {
            _malzemeOneriService = malzemeOneriService;
            _bolumService = bolumService;
            _malzemeService = malzemeService;
            _stokService = stokService;
        }

        // Tüm Önerileri Listele (Sadece Admin)
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            // İlişkili tabloyu (Bölüm bilgisi) dahil ederek çekiyoruz.
            using (var _context = new Context())
            {
                var values = _context.MalzemeOnerileri
                    .Include(x => x.OnerenBolum)
                    .OrderByDescending(x => x.OlusturulmaTarihi)
                    .ToList();
                return View(values);
            }
        }

        // Yeni Öneri Sayfası (Personel)
        [HttpGet]
        public IActionResult OneriOlustur()
        {
            var bolumler = _bolumService.TGetList().Where(x => x.BolumAdi != "Merkez Ambar").ToList();
            ViewBag.Bolumler = new SelectList(bolumler, "BolumId", "BolumAdi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OneriOlustur(MalzemeOneri p)
        {
            try
            {
                p.OlusturulmaTarihi = DateTime.Now;
                p.Durum = "Beklemede";
                p.Miktar = 0; // Varsayılan değer
                
                // HATA KORUMASI: Boş değerler veritabanı hatasına yol açmasın diye "" atanıyor
                if (p.Aciklama == null) p.Aciklama = "";
                if (p.YoneticiCevabi == null) p.YoneticiCevabi = "";

                _malzemeOneriService.TAdd(p);
                TempData["SuccessMessage"] = "Öneriniz başarıyla ambar yönetimine iletildi.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Hata: " + ex.Message;
                var bolumler = _bolumService.TGetList().Where(x => x.BolumAdi != "Merkez Ambar").ToList();
                ViewBag.Bolumler = new SelectList(bolumler, "BolumId", "BolumAdi");
                return View(p);
            }
        }

        // Öneriyi Reddet/Sil (Sadece Admin)
        [Authorize(Roles = "Admin")]
        public IActionResult OneriSil(int id)
        {
            var value = _malzemeOneriService.TGetById(id);
            if (value != null)
            {
                _malzemeOneriService.TDelete(value);
                TempData["SuccessMessage"] = "Öneri başarıyla silindi.";
            }
            return RedirectToAction("Index");
        }

        // Öneriyi Onayla veya Reddet (Yönetici Cevabıyla)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult OneriDurumGuncelle(int id, string yeniDurum, string yoneticiCevabi)
        {
            var value = _malzemeOneriService.TGetById(id);
            if (value != null)
            {
                value.Durum = yeniDurum;
                value.YoneticiCevabi = yoneticiCevabi ?? "";
                _malzemeOneriService.TUpdate(value);

                // OTOMATIKLESTIRICI SISTEM
                if (yeniDurum == "Onaylandı")
                {
                    string onerilenMalzemeAdi = value.MalzemeAdi.Trim();

                    // 1. Aynı isimdeki (büyük/küçük harf duyarsız) bekleyen diğer önerileri bul ve otomatik onayla
                    var bekleyenOneriler = _malzemeOneriService.TGetList()
                        .Where(x => x.Durum == "Beklemede" && 
                                    x.OneriId != id && 
                                    x.MalzemeAdi.Trim().Equals(onerilenMalzemeAdi, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    foreach (var oneri in bekleyenOneriler)
                    {
                        oneri.Durum = "Onaylandı";
                        oneri.YoneticiCevabi = "Farklı bir birimin aynı yönlü talebiyle birlikte onaylandı. " + (yoneticiCevabi ?? "");
                        _malzemeOneriService.TUpdate(oneri);
                    }

                    // 2. Malzemeyi resmi kataloğa ekle (Eğer daha önce eklenmemişse)
                    var mevcutMalzeme = _malzemeService.TGetList()
                        .FirstOrDefault(x => x.MalzemeAdi.Trim().Equals(onerilenMalzemeAdi, StringComparison.OrdinalIgnoreCase));

                    int malzemeId;
                    if (mevcutMalzeme != null)
                    {
                        malzemeId = mevcutMalzeme.MalzemeId;
                    }
                    else
                    {
                        var yeniMalzeme = new Malzeme
                        {
                            MalzemeAdi = onerilenMalzemeAdi,
                            Birim = "Adet", // Varsayılan birim oluştur
                            Aciklama = "Personel önerisi üzerinden otomatik oluşturuldu. " + (value.Aciklama ?? "")
                        };
                        _malzemeService.TAdd(yeniMalzeme);
                        malzemeId = yeniMalzeme.MalzemeId;
                    }

                    // 3. Merkez ambara sıfırlık (0) stok kaydı aç ki ambar ürün girişi yapabilsin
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
                }

                TempData["SuccessMessage"] = "Öneri '" + yeniDurum + "' olarak güncellendi ve sistemdeki gerekli tanımlamalar otomatik yapıldı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Öneri bulunamadı.";
            }
            return RedirectToAction("Index");
        }

        // Personeller İçin Tüm Önerilerin Durumlarını Görme Sayfası
        public IActionResult TumOneriler()
        {
            using (var _context = new Context())
            {
                var values = _context.MalzemeOnerileri
                    .Include(x => x.OnerenBolum)
                    .OrderByDescending(x => x.OlusturulmaTarihi)
                    .ToList();
                return View(values);
            }
        }
    }
}
