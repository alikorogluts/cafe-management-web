using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Data.SqlClient;

namespace AMC.Services
{
    public class LoginHelperDb
    {
        

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _connectionString;


        // Constructor ile IHttpContextAccessor'ı alıyoruz
        public LoginHelperDb(IHttpContextAccessor httpContextAccessor, IOptions<DatabaseSettings> settings)
        {
            _httpContextAccessor = httpContextAccessor;
            _connectionString = settings.Value.DefaultConnection;
        }
        // Kullanıcı bilgilerini parametre olarak alacak metot
        public void KayitOl(string ad, string soyad, string eposta, string telefon, string sifre, string verificationCode, DateTime? uyelikBitisTarihi)
        {
            // SQL INSERT komutu
            string query = @"
                INSERT INTO Kullanıcılar (Ad, Soyad, Eposta, Telefon, Sifre, VerificationCode, UyelikBitisTarihi)
                VALUES (@Ad, @Soyad, @Eposta, @Telefon, @Sifre, @VerificationCode, @UyelikBitisTarihi)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parametreleri ekle
                    command.Parameters.AddWithValue("@Ad", ad);
                    command.Parameters.AddWithValue("@Soyad", soyad);
                    command.Parameters.AddWithValue("@Eposta", eposta);
                    command.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon); // Telefon opsiyonel, null olabilir
                    command.Parameters.AddWithValue("@Sifre", sifre);
                    command.Parameters.AddWithValue("@VerificationCode", string.IsNullOrEmpty(verificationCode) ? (object)DBNull.Value : verificationCode); // Doğrulama kodu opsiyonel
                    command.Parameters.AddWithValue("@UyelikBitisTarihi", uyelikBitisTarihi ?? (object)DBNull.Value); // Uyelik bitiş tarihi opsiyonel

                    try
                    {
                        // Bağlantıyı aç ve komutu çalıştır
                        connection.Open();
                        command.ExecuteNonQuery();
                        Console.WriteLine("Kayıt başarılı!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Bir hata oluştu: " + ex.Message);
                    }
                }
            }
        }
        public List<string> KullaniciGoster()
        {
            string query = "SELECT Eposta FROM Kullanıcılar";
            List<string> epostalar = new List<string>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                epostalar.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata mesajını loglamak ya da uygun bir şekilde işlemek için burayı kullanın.
                Console.WriteLine($"Hata: {ex.Message}");
                throw; // Hatanın üst katmana iletilmesi
            }

            return epostalar;
        }



        public bool loginKontrol(string email, string sifre)
        {
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sifre))
            {
                return false;
            }

            string query = "SELECT * FROM Kullanıcılar WHERE Eposta = @Eposta AND Sifre = @Sifre";

            using (SqlConnection baglanti = new SqlConnection(_connectionString))
            {



                using (SqlCommand komut = new SqlCommand(query, baglanti))
                {
                    komut.Parameters.AddWithValue("@Eposta", email);
                    komut.Parameters.AddWithValue("@Sifre", sifre);

                    baglanti.Open();

                    using (SqlDataReader reader = komut.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(reader.GetOrdinal("KullaniciId"));
                            string userName = reader.GetString(reader.GetOrdinal("Ad"));
                            string userSurname = reader.GetString(reader.GetOrdinal("Soyad"));

                            // IHttpContextAccessor ile session'a erişim
                            _httpContextAccessor.HttpContext.Session.SetInt32("KullaniciId", userId);
                            _httpContextAccessor.HttpContext.Session.SetString("KullaniciAdi", userName+" "+userSurname);


                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }



            }
        }

    }
}
