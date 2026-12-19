using AMC.Models;
using AMC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AMC.Controllers
{
    public class BarReceteController : Controller
    {
        private readonly ILogger<BarReceteController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ReceteHelperDb _recete;
        private readonly UrunHelperDb _urunler;
        private readonly BarVeIslenmisHelper _barVeIslenmisHelper;

        public BarReceteController(IHttpContextAccessor httpContextAccessor, ReceteHelperDb receteHelperDb, ILogger<BarReceteController> logger, UrunHelperDb urunHelperDb, BarVeIslenmisHelper barVeIslenmisHelper)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _recete = receteHelperDb;
            _urunler = urunHelperDb;
            _barVeIslenmisHelper = barVeIslenmisHelper;
        }

        public int kullaniciIDGet()
        {
            int? kullaniciId = _httpContextAccessor.HttpContext.Session.GetInt32("KullaniciId");
            return kullaniciId ?? 0;
        }

        public async Task<IActionResult> barRecete()
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID == 0)
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }

            var receteler = await _recete.ReceteGoster(kullaniciID, "Bar");
            var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
            var model = new BarReceteModel
            {
                Receteler = receteler,
                Urunler = urunler
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> receteKaydet(string MenuAdi, int UrunId, decimal ReceteGrami)
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID == 0)
            {
                
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }

            int menuId = _recete.CheckOrInsertMenu(MenuAdi, kullaniciID);
            if (menuId == 0)
            {
                ViewData["mesaj"] = "CheckOrInserMenu return 0\nKayıt İşlemi Başarısız";
            }
            else
            {
                string mesaj = _recete.ReceteEkle(kullaniciID, UrunId, menuId, "Bar", ReceteGrami);
                if (mesaj == "Kayıt Başarılı"||mesaj== "Bu ürün daha önce eklenmiş.")
                {
                    ViewData["mesaj"] = mesaj;

                    try
                    {
                        _barVeIslenmisHelper.UpdateMenuTotalCost(MenuAdi, kullaniciID);
                    }
                    catch (Exception ex)
                    {
                        ViewData["mesaj"] = "UpdateMenuTotalCost Hata: " + ex.Message;
                    }
                }
                else
                {
                    ViewData["mesaj"] = "Kayıt İşlemi Başarısız";
                }
            }

            var receteler = await _recete.ReceteGoster(kullaniciID, "Bar");
            var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
            var model = new BarReceteModel
            {
                Receteler = receteler,
                Urunler = urunler
            };
            return View("barRecete", model);
        }

        [HttpPost]
        [Route("barRecete/receteSil/{receteid}")]
        public async Task<IActionResult> receteSil(int receteId, int urunId, int menuId, string menuAdi)
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID == 0)
            {
                
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }

            string mesaj = _recete.ReceteSil(urunId, kullaniciID, receteId, menuId, menuAdi);
            if (mesaj == "Silme Başarılı")
            {
                ViewData["mesaj"] = mesaj;

                try
                {
                    _barVeIslenmisHelper.UpdateMenuTotalCost(menuAdi, kullaniciID);
                }
                catch (Exception ex)
                {
                    mesaj = "UpdateMenuTotalCost Hata: " + ex.Message;
                }
            }
            
            var receteler = await _recete.ReceteGoster(kullaniciID, "Bar");
            var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
            var model = new BarReceteModel
            {
                Receteler = receteler,
                Urunler = urunler
            };
            ViewData["mesaj"] = mesaj;
            return View("barRecete", model);
        }
    }
}
