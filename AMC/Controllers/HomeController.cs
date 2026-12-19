using AMC.Models;
using AMC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks; 

namespace AMC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<HomeController> _logger;
        private readonly SatilanUrunHacmiHelper _satilanUrunHacmiHelper;

        public HomeController(IHttpContextAccessor httpContextAccessor, ILogger<HomeController> logger, SatilanUrunHacmiHelper satilanUrunHacmiHelper)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _satilanUrunHacmiHelper = satilanUrunHacmiHelper;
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

        // Asenkron metod olarak güncellenmiş
        public async Task<IActionResult> Index()
        {
            // Session'dan KullaniciId'yi almak
            int kullaniciID = kullaniciIDGet();

            if (kullaniciID == 0)
            {
                ViewData["KullaniciId"] = "Kullanıcı ID'si bulunamadı";
                return RedirectToAction("Login", "login");
            }
            else
            {
                // Asenkron olarak veri çekme işlemi
                var MenuGoster = await _satilanUrunHacmiHelper.MenuGoster(kullaniciID);
                var GetAylikSatisDetaylari = await _satilanUrunHacmiHelper.GetAylikSatisDetaylari(kullaniciID);

                var model = new SatilanUrunHacmiModel
                {
                    Menuler = MenuGoster,
                    Satislar = GetAylikSatisDetaylari,
                };

                return View(model);
            }
        }
    }
}
