using AMC.Models;
using AMC.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;

namespace AMC.Controllers
{
    public class UrunlerController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UrunHelperDb _urunler;
        private readonly ILogger<UrunlerController> _logger;


        public UrunlerController(IHttpContextAccessor httpContextAccessor, UrunHelperDb urunHelperDb, ILogger<UrunlerController> logger)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _urunler = urunHelperDb;
        }

        public int kullaniciIDGet()
        {
            int? kullaniciId = _httpContextAccessor.HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId.HasValue)
            {
                return kullaniciId.Value;
                
            }
            else
            {
                return 0;
            }


        }
        public async Task<IActionResult> urunler()
        {

            int kullaniciID=kullaniciIDGet();

            if (kullaniciID==0)
            {
                
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return View();
            }
            else
            {
                var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
                return View(urunler);
            }
        }

        [HttpPost]
        public async Task<IActionResult> urunEkle(string urunler, decimal ucret, decimal kilogram)
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID != 0)
            {
                string mesaj = _urunler.urunEkle(urunler, ucret, (int)kilogram, kullaniciID);
                var yeniurunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
                ViewData["mesaj"] = mesaj;
                return View("urunler", yeniurunler); // Aynı görünümü döndür
            }
            else
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return View("urunler"); // Aynı görünümü döndür
            }
        }


        [HttpPost]
        [Route("urunler/urunSil/{urunId}")]
        public async Task<IActionResult> urunSil(int urunId)
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID!=0)
            {
                string mesaj = _urunler.UrunSil(urunId, kullaniciID);
                var yeniurunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
                ViewData["mesaj"] = mesaj;
                return View("urunler", yeniurunler); // Aynı görünümü döndür
            }
            else
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return View("urunler"); // Aynı görünümü döndür
            }

        }


    }
}
