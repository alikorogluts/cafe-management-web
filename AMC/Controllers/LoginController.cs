using AMC.Models;
using AMC.Services;
using Microsoft.AspNetCore.Mvc;
using MailKit.Net.Smtp;
using MimeKit;
using System.Diagnostics;
using System.Drawing;



namespace AMC.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginHelperDb _dbEkle;
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration _configuration;

        public LoginController(ILogger<LoginController> logger, LoginHelperDb dbEkle, IConfiguration configuration)
        {
            _logger = logger;
            _dbEkle = dbEkle;
            _configuration = configuration;
        }

        public IActionResult login()
        {
            return View();
        }



        [HttpPost]
        public IActionResult login(string email, string sifre)
        {
          if(  _dbEkle.loginKontrol(email, sifre))
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View();
            }
            
        }





        public IActionResult kayitOl()
        {
            return View();
        }

        [HttpPost]
        public IActionResult kayitOl(string ad, string soyad, string eposta, string telefon, string sifre, string sifreTekrar)
        {
            // E-posta adresi mevcut mu kontrol et
            List<string> mevcutepostalar = _dbEkle.KullaniciGoster();
            if (mevcutepostalar.Contains(eposta))
            {
                ModelState.AddModelError("", "Bu e-posta adresi zaten kullanımda.");
                return View();
            }

            if (sifre != sifreTekrar)
            {
                ModelState.AddModelError("", "Şifreler uyuşmuyor.");
                return View();
            }

            // Rastgele doğrulama kodu üret
            Random random = new Random();
            int code = random.Next(100000, 1000000);

            try
            {
                MimeMessage mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress(_configuration["Email:SenderName"], _configuration["Email:SenderEmail"]));
                mimeMessage.To.Add(new MailboxAddress("User", eposta));
                mimeMessage.Subject = "Doğrulama Kodu";

                var bodyBuilder = new BodyBuilder
                {
                    TextBody = $"Kayıt işlemi için doğrulama kodunuz: {code}"
                };
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                using (SmtpClient smtpClient = new SmtpClient())
                {
                    smtpClient.Connect(_configuration["Email:SmtpServer"], int.Parse(_configuration["Email:SmtpPort"]), false);
                    smtpClient.Authenticate(_configuration["Email:SenderEmail"], _configuration["Email:SmtpPassword"]);
                    smtpClient.Send(mimeMessage);
                    smtpClient.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"E-posta gönderilirken hata oluştu: {ex.Message}");
                return View();
            }

            // Doğrulama kodunu ve diğer verileri oturumda sakla
            HttpContext.Session.SetInt32("VerificationCode", code);
            HttpContext.Session.SetString("Ad", ad);
            HttpContext.Session.SetString("Soyad", soyad);
            HttpContext.Session.SetString("Eposta", eposta);
            HttpContext.Session.SetString("Telefon", telefon);
            HttpContext.Session.SetString("Sifre", sifre);

            return RedirectToAction("epostaKontrol");




        }






        public IActionResult epostaKontrol()
        {
            return View();
        }

        [HttpPost]
        public IActionResult epostaKontrol(int kod)
        {
            int? storedCode = HttpContext.Session.GetInt32("VerificationCode");

            if (storedCode == null || kod != storedCode)
            {
                ModelState.AddModelError("", "Doğrulama kodu hatalı.");
                return View();
            }

            // Oturumdan kayıt bilgilerini al
            string ad = HttpContext.Session.GetString("Ad");
            string soyad = HttpContext.Session.GetString("Soyad");
            string eposta = HttpContext.Session.GetString("Eposta");
            string telefon = HttpContext.Session.GetString("Telefon");
            string sifre = HttpContext.Session.GetString("Sifre");

            // Kullanıcıyı kaydet
            _dbEkle.KayitOl(ad, soyad, eposta, telefon, sifre, kod.ToString(), null);

            return RedirectToAction("login");
        }
    }
}

