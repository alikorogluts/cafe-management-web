using AMC.Models;
using AMC.Services;
using Microsoft.AspNetCore.Mvc;

namespace AMC.Controllers
{
    public class MutfakReceteController : Controller
    {
        private readonly ILogger<MutfakReceteController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ReceteHelperDb _recete;
        private readonly UrunHelperDb _urunler;
        private readonly MutfakReceteHelper _mutfakReceteHelper;


        public MutfakReceteController(IHttpContextAccessor httpContextAccessor, ReceteHelperDb receteHelperDb, ILogger<MutfakReceteController> logger, UrunHelperDb urunHelperDb ,MutfakReceteHelper mutfakReceteHelper)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _recete = receteHelperDb;
            _urunler = urunHelperDb;
            _mutfakReceteHelper = mutfakReceteHelper;
        }
        public int kullaniciIDGet()
        {
            int? kullaniciId = _httpContextAccessor.HttpContext.Session.GetInt32("KullaniciId");
            return kullaniciId ?? 0;
        }



        public async Task<IActionResult> mutfakRecete()
        {
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID == 0)
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }
            

                var receteler = await _recete.ReceteGoster(kullaniciID, "Mutfak");
                var urunler = await _urunler.UrunGoster(kullaniciID, "");
               // var recetelereklenecek = await _recete.ReceteGoster(kullaniciID, "Islenmis");
                var model = new MutfakReceteModel
                {
                    Receteler = receteler,
                    Urunler = urunler,
                    
                };
                return View(model);
            
        }



        [HttpPost]
        public async Task<IActionResult> receteKaydet(string MenuAdi, int UrunId, decimal ReceteGrami,string UrunAdi)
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
                string mesaj = _recete.ReceteEkle(kullaniciID, UrunId, menuId, "Mutfak", ReceteGrami);
                if (mesaj == "Kayıt Başarılı" || mesaj == "Bu ürün daha önce eklenmiş.")
                {
                    ViewData["mesaj"] = mesaj;

                    try
                    {
                       _mutfakReceteHelper.MutfakReceteProcedure(MenuAdi, kullaniciID);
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



            
            var receteler = await _recete.ReceteGoster(kullaniciID, "Mutfak");
                var urunler = await _urunler.UrunGoster(kullaniciID, "");
                var recetelereklenecek = await _recete.ReceteGoster(kullaniciID, "Islenmis");
                var model = new MutfakReceteModel
                {
                    Receteler = receteler,
                    Urunler = urunler,
                    
                };
                return View("mutfakRecete", model);
            
        }



        [HttpPost]
        [Route("mutfakRecete/receteSil/{receteid}")]
        public async Task<IActionResult> receteSil(int receteId, int urunId, int menuId, string menuAdi)
        {
            int kullaniciID = kullaniciIDGet();



            if (kullaniciID == 0)
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return RedirectToAction("Login", "login"); // Giriş sayfasına yönlendirme
            }

            
                string mesaj = _recete.ReceteSil(urunId, kullaniciID, receteId, menuId, menuAdi);
                var receteler = await _recete.ReceteGoster(kullaniciID, "Mutfak");
                var urunler = await _urunler.UrunGoster(kullaniciID, "");
                var recetelereklenecek = await _recete.ReceteGoster(kullaniciID, "Islenmis");
                var model = new MutfakReceteModel
                {
                    Receteler = receteler,
                    Urunler = urunler,
                    
                };
                ViewData["mesaj"] = mesaj;
                return View("mutfakRecete", model);
            
            
               
                
            
        }


    }
}

