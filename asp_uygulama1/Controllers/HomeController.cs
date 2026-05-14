using System.Diagnostics;
using asp_uygulama1.Models;
using Microsoft.AspNetCore.Mvc;
using BusinnesLayer.Abstract;
using System.Linq;

using Microsoft.AspNetCore.Authorization;

namespace asp_uygulama1.Controllers
{
    //*sadece giriş yapmış kullanıcılar erişebilir.***
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITalepService _talepService;
        private readonly IBolumService _bolumService;
        private readonly IMalzemeService _malzemeService;
        private readonly IStokService _stokService;

        public HomeController(ILogger<HomeController> logger, ITalepService talepService, IBolumService bolumService, IMalzemeService malzemeService, IStokService stokService)
        {
            _logger = logger;
            _talepService = talepService;
            _bolumService = bolumService;
            _malzemeService = malzemeService;
            _stokService = stokService;
        }

        public IActionResult Index()
        {
            ViewBag.ToplamBolum = _bolumService.TGetList().Count;
            ViewBag.ToplamMalzeme = _malzemeService.TGetList().Count;
            ViewBag.BekleyenTalepler = _talepService.TGetList().Count(x => x.Durum == "Beklemede" || (x.Durum != null && x.Durum.Contains("Kısmen")));
            ViewBag.KritikStok = _stokService.TGetList().Count(x => x.Miktar < 5); // Örnek olarak 5 ve altını kritik kabul ettik

            return View();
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

        public IActionResult test()
        {
            return View();

        }
    }
}