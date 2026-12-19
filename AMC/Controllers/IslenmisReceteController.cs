using AMC.Models;
using AMC.Services;
using Microsoft.AspNetCore.Mvc;

namespace AMC.Controllers
{
    public class IslenmisReceteController : Controller
    {
        private readonly ILogger<IslenmisReceteController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ReceteHelperDb _recete;
        private readonly UrunHelperDb _urunler;
        private readonly BarVeIslenmisHelper _barVeIslenmisHelper;


        public IslenmisReceteController(IHttpContextAccessor httpContextAccessor, ReceteHelperDb receteHelperDb, ILogger<IslenmisReceteController> logger,UrunHelperDb urunHelperDb, BarVeIslenmisHelper barVeIslenmisHelper)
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



        public async Task<IActionResult> islenmisRecete()
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID == 0)
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }
            
            
                
                var receteler = await _recete.ReceteGoster(kullaniciID,"Islenmis");
                var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
                var model = new IslenmisReceteModel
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
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }

            int menuId = _recete.CheckOrInsertMenu(MenuAdi, kullaniciID);

            if (menuId == 0)
            {
                ViewData["mesaj"] = "CheckOrInserMenu return 0\nKayıt İşlemi Başarısız";
            }

            else
            {
                string mesaj = _recete.ReceteEkle(kullaniciID, UrunId, menuId, "Islenmis", ReceteGrami);
                if (mesaj == "Kayıt Başarılı" || mesaj == "Bu ürün daha önce eklenmiş.")
                {
                    ViewData["mesaj"] = mesaj;

                    try
                    {
                        _barVeIslenmisHelper.UpdateMenuTotalCost(MenuAdi, kullaniciID);
                        _barVeIslenmisHelper.IslenmisReceteProcedure(MenuAdi, kullaniciID,"Islenmis");
                    }
                    catch (Exception ex)
                    {
                        ViewData["mesaj"] = "UpdateMenuTotalCost veya IslenmisReceteProcedure Hata: " + ex.Message;
                    }
                }
                else
                {
                    ViewData["mesaj"] = "Kayıt İşlemi Başarısız";
                }
            }




                var receteler = await _recete.ReceteGoster(kullaniciID, "Islenmis");
                var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
                var model = new IslenmisReceteModel
                {
                    Receteler = receteler,
                    Urunler = urunler
                };
             
                return View("islenmisRecete",model);
            
        }



        [HttpPost]
        [Route("islenmisReceteler/receteSil/{receteid}")]
        public async Task<IActionResult> receteSil(int receteId,int urunId ,int menuId,string menuAdi)
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID != 0)
            {
                string mesaj = _barVeIslenmisHelper.IslenmisReceteSil(urunId,kullaniciID,receteId,menuId,menuAdi);
                


                var receteler = await _recete.ReceteGoster(kullaniciID, "Islenmis");
                var urunler = await _urunler.UrunGoster(kullaniciID, "AND Islenmismi=0");
                var model = new IslenmisReceteModel
                {
                    Receteler = receteler,
                    Urunler = urunler
                };
                ViewData["mesaj"] = mesaj;
                return View("islenmisRecete", model);
            }
            else
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return View("islenmisRecete");
            }
        }


    }
}

