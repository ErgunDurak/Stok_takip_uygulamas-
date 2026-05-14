using Microsoft.AspNetCore.Mvc;
using BusinnesLayer.Abstract;
using EntityLayer.Concreate;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace asp_uygulama1.Controllers
{
    [Authorize]
    public class TalepController : Controller
    {
        private readonly ITalepService _talepService;
        private readonly IStokService _stokService;
        private readonly IBolumService _bolumService;

        public TalepController(ITalepService talepService, IStokService stokService, IBolumService bolumService)
        {
            _talepService = talepService;
            _stokService = stokService;
            _bolumService = bolumService;
        }

        // Tüm Talepleri Ambar Paneli Olarak Gösterme (Sadece Admin Görebilir)
        [Authorize(Roles = "Admin")]
        public IActionResult TalepleriYonet()
        {
            var values = _talepService.TGetList();
            var bolumler = _bolumService.TGetList();
            var merkezAmbar = bolumler.FirstOrDefault(x => 
                x.BolumAdi.Trim().Equals("Merkez Ambar", StringComparison.OrdinalIgnoreCase) || 
                x.BolumAdi.Trim().Equals("MerkezAmbar", StringComparison.OrdinalIgnoreCase));

            var merkezStoklar = new Dictionary<int, int>();
            if (merkezAmbar != null)
            {
                merkezStoklar = _stokService.TGetList()
                    .Where(x => x.BolumId == merkezAmbar.BolumId)
                    .GroupBy(x => x.MalzemeId) 
                    .ToDictionary(k => k.Key, v => v.Sum(x => x.Miktar));
            }
            else
            {
                TempData["ErrorMessage"] = "Sistemde 'Merkez Ambar' bulunamadı! Lütfen bir bölümü 'Merkez Ambar' olarak adlandırın.";
            }
            
            ViewBag.MerkezStoklar = merkezStoklar;
            return View(values);
        }

        // Belirli Bir Bölüme Ait Talepleri Görme (Bölüm kendi taleplerini görebilir)
        public IActionResult Index(int id)
        {
            var values = _talepService.BolumeTalepleriGetir(id);
            return View(values);
        }

        // Talebi Kısmi veya Tam Onaylama (Sadece Admin Yapabilir)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult TalepOnayla(int id, int gonderilenMiktar)
        {
            try 
            {
                var talep = _talepService.TGetById(id);
                if (talep == null)
                {
                    TempData["ErrorMessage"] = "Talep kaydı bulunamadı.";
                    return RedirectToAction("TalepleriYonet");
                }
                
                if (gonderilenMiktar <= 0)
                {
                    TempData["ErrorMessage"] = "Gönderilecek miktar 0'dan büyük olmalı.";
                    return RedirectToAction("TalepleriYonet");
                }

                // 1. MERKEZ AMBAR'I GÜVENLİ BİR ŞEKİLDE BUL
                var bolumler = _bolumService.TGetList();
                var merkezAmbar = bolumler.FirstOrDefault(x => 
                    x.BolumAdi.Trim().Equals("Merkez Ambar", StringComparison.OrdinalIgnoreCase) || 
                    x.BolumAdi.Trim().Equals("MerkezAmbar", StringComparison.OrdinalIgnoreCase));

                if (merkezAmbar == null)
                {
                    TempData["ErrorMessage"] = "'Merkez Ambar' adında bir bölüm bulunamadı. Stok hareketi yapılamıyor.";
                    return RedirectToAction("TalepleriYonet");
                }

                var stoklar = _stokService.TGetList();
                var merkezStok = stoklar
                    .FirstOrDefault(x => x.BolumId == merkezAmbar.BolumId && x.MalzemeId == talep.MalzemeId);

                // Stok yeterliliğini kontrol et
                if (merkezStok == null || merkezStok.Miktar <= 0)
                {
                    TempData["ErrorMessage"] = "Merkez depoda bu ürün bulunmuyor.";
                    return RedirectToAction("TalepleriYonet");
                }
                
                if (merkezStok.Miktar < gonderilenMiktar)
                {
                    TempData["ErrorMessage"] = "Depoda sadece " + merkezStok.Miktar + " adet ürün var. Talep edilen miktar karşılanamıyor.";
                    return RedirectToAction("TalepleriYonet");
                }

                // 2. STOK TRANSFERİ (Merkez'den Düş, Birime Ekle)
                // Merkezden Düş:
                merkezStok.Miktar -= gonderilenMiktar;
                _stokService.TUpdate(merkezStok);

                // Birime Ekle:
                var birimStok = stoklar
                    .FirstOrDefault(x => x.BolumId == talep.BolumId && x.MalzemeId == talep.MalzemeId);

                if (birimStok != null)
                {
                    birimStok.Miktar += gonderilenMiktar;
                    _stokService.TUpdate(birimStok);
                }
                else
                {
                    _stokService.TAdd(new Stok
                    {
                        BolumId = talep.BolumId,
                        MalzemeId = talep.MalzemeId,
                        Miktar = gonderilenMiktar
                    });
                }

                // 3. TALEP GÜNCELLEME
                int toplamSevkEdilen = talep.KarsilananMiktar + gonderilenMiktar;
                int kalanTalepMiktari = talep.TalepMiktari - gonderilenMiktar;

                if (kalanTalepMiktari <= 0)
                {
                    talep.TalepMiktari = 0;
                    talep.KarsilananMiktar = toplamSevkEdilen;
                    talep.Durum = "Teslim Edildi";
                }
                else
                {
                    talep.TalepMiktari = kalanTalepMiktari;
                    talep.KarsilananMiktar = toplamSevkEdilen;
                    talep.Durum = "Kısmen Gönderildi (" + toplamSevkEdilen + " Toplam)";
                }

                _talepService.TUpdate(talep);
                TempData["SuccessMessage"] = "Talep başarıyla onaylandı ve stok transferi gerçekleştirildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Hata oluştu: " + ex.Message;
            }

            return RedirectToAction("TalepleriYonet");
        }

        // Genel durum güncellemeleri (Sadece Admin Yapabilir)
        [Authorize(Roles = "Admin")]
        public IActionResult DurumGuncelle(int id, string yeniDurum)
        {
            try
            {
                var talep = _talepService.TGetById(id);
                if (talep != null)
                {
                    talep.Durum = yeniDurum;
                    _talepService.TUpdate(talep);
                    TempData["SuccessMessage"] = "Talep durumu başarıyla güncellendi: " + yeniDurum;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Durum güncellenirken bir hata oluştu.";
            }
            return RedirectToAction("TalepleriYonet");
        }

        [HttpGet]
        public IActionResult TalepOlustur(int bId, int mId)
        {
            // bId gelmemişse (örn. direkt URL ile gelinmişse) bölüm listesine yönlendir
            if (bId == 0)
            {
                TempData["ErrorMessage"] = "Lütfen önce bölümünüzü seçin, ardından 'Malzeme Talep Et' butonuna basın.";
                return RedirectToAction("Index", "Bolum");
            }

            ViewBag.bId = bId;
            ViewBag.mId = mId;

            // Merkez Ambar'ı ismiyle güvenli şekilde _bolumService üzerinden bul
            var merkezAmbarBolum = _bolumService.TGetList().FirstOrDefault(x =>
                x.BolumAdi.Trim().Equals("Merkez Ambar", StringComparison.OrdinalIgnoreCase) ||
                x.BolumAdi.Trim().Equals("MerkezAmbar", StringComparison.OrdinalIgnoreCase));

            if (merkezAmbarBolum == null)
            {
                TempData["ErrorMessage"] = "Sistemde 'Merkez Ambar' adında bir bölüm bulunamadı. Lütfen ambar yöneticisiyle iletişime geçin.";
                return RedirectToAction("Index", "Bolum");
            }

            int merkezId = merkezAmbarBolum.BolumId;

            // Merkez ambardaki stokları malzeme dropdown için hazırla
            var malzemeler = _stokService.TGetList()
                .Where(x => x.BolumId == merkezId && x.Malzeme != null)
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Text = x.Malzeme.MalzemeAdi + " (Mevcut: " + x.Miktar + ")",
                    Value = x.MalzemeId.ToString()
                }).ToList();

            ViewBag.Malzemeler = malzemeler;
            return View();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult TalepOlustur()
        {
            // Form değerlerini elle, güvenli şekilde oku
            bool bolumOk = int.TryParse(Request.Form["BolumId"], out int bolumId);
            bool malzemeOk = int.TryParse(Request.Form["MalzemeId"], out int malzemeId);
            bool miktarOk = int.TryParse(Request.Form["TalepMiktari"], out int talepMiktari);
            string aciklama = Request.Form["Aciklama"].ToString().Trim();

            // Validasyonlar
            if (!bolumOk || bolumId == 0)
            {
                TempData["ErrorMessage"] = "Bölüm bilgisi eksik veya geçersiz. Lütfen bölüm listesinden tekrar deneyin.";
                return RedirectToAction("Index", "Bolum");
            }

            if (!malzemeOk || malzemeId == 0)
            {
                TempData["ErrorMessage"] = "Lütfen listeden bir malzeme seçiniz.";
                return Redirect($"/Talep/TalepOlustur?bId={bolumId}");
            }

            if (!miktarOk || talepMiktari <= 0)
            {
                TempData["ErrorMessage"] = "Lütfen geçerli bir miktar giriniz (en az 1).";
                return Redirect($"/Talep/TalepOlustur?bId={bolumId}");
            }

            // Bölüm ve Malzeme gerçekten var mı? (FK koruma)
            var bolum = _bolumService.TGetById(bolumId);
            if (bolum == null)
            {
                TempData["ErrorMessage"] = $"ID={bolumId} olan bölüm veritabanında bulunamadı.";
                return RedirectToAction("Index", "Bolum");
            }

            var malzeme = _stokService.TGetList().FirstOrDefault(x => x.MalzemeId == malzemeId && x.Malzeme != null);
            if (malzeme == null)
            {
                TempData["ErrorMessage"] = $"Seçilen malzeme (ID={malzemeId}) sistemde bulunamadı veya Merkez Ambar'da mevcut değil.";
                return Redirect($"/Talep/TalepOlustur?bId={bolumId}");
            }

            try
            {
                var talep = new Talep
                {
                    BolumId     = bolumId,
                    MalzemeId   = malzemeId,
                    TalepMiktari    = talepMiktari,
                    KarsilananMiktar = 0,
                    TalepTarihi = DateTime.Now,
                    Durum       = "Beklemede",
                    Aciklama    = string.IsNullOrEmpty(aciklama) ? "" : aciklama
                };

                _talepService.TAdd(talep);
                TempData["SuccessMessage"] = "Talebiniz başarıyla oluşturuldu. Ambar sorumlusu en kısa sürede inceleyecektir.";
                return RedirectToAction("Index", "Bolum");
            }
            catch (Exception ex)
            {
                string hata = ex.Message + (ex.InnerException != null ? " → " + ex.InnerException.Message : "");
                TempData["ErrorMessage"] = "Talep kaydedilirken hata oluştu: " + hata;
                return Redirect($"/Talep/TalepOlustur?bId={bolumId}");
            }
        }
    }
}
