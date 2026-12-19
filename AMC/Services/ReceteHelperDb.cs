using Microsoft.Extensions.Options;
using Microsoft.Data.SqlClient;
using System.Data;
using AMC.Models;


namespace AMC.Services
{
    public class ReceteHelperDb
    {
        private readonly string _connectionString;
        bool urunVarMi = false;
        string kontrolQuery = "SELECT COUNT(*) FROM Receteler WHERE UrunId = @UrunId AND KullaniciId = @KullaniciId AND MenuId =@MenuId";

        public ReceteHelperDb(IOptions<DatabaseSettings> settings)
        {

            _connectionString = settings.Value.DefaultConnection;
        }



        

        public int CheckOrInsertMenu(string inputMenuAdi , int kullaniciId)
        {
            int outputMenuId = 0;

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("CheckOrInsertMenu", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Giriş parametresi
                    command.Parameters.AddWithValue("@inputMenuAdi", inputMenuAdi);
                    command.Parameters.AddWithValue("@inputKullaniciId", kullaniciId);

                    // Çıkış parametresi
                    SqlParameter outputParam = new SqlParameter("@outputMenuId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    // Çıkış parametresini al
                    outputMenuId = (int)outputParam.Value;
                }
            }

            
             
            return outputMenuId;

        }








        public string ReceteEkle(int kullaniciId, int urunId, int menuId, string kategori, decimal receteGrami)
        {
            string qurey = "INSERT INTO Receteler (KullaniciId, MenuId, UrunId, Kategori, ReceteGrami) " +
                "VALUES (@KullaniciId, @MenuId, @UrunId, @Kategori, @ReceteGrami)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand kontrol = new SqlCommand(kontrolQuery, connection))
                {
                    kontrol.Parameters.AddWithValue("@UrunId", urunId);
                    kontrol.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                    kontrol.Parameters.AddWithValue("@MenuId", menuId);

                    connection.Open();
                    int sayi = (int)kontrol.ExecuteScalar();
                    urunVarMi = sayi > 0;
                    connection.Close();
                }


                if (urunVarMi)
                {
                    return ("Bu ürün eklediğiniz menüye daha önce eklenmiş.");
                }
                else
                {


                    using (SqlCommand command = new SqlCommand(qurey, connection))
                    {
                        command.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        command.Parameters.AddWithValue("@MenuId", menuId);
                        command.Parameters.AddWithValue("@UrunId", urunId);
                        command.Parameters.AddWithValue("@Kategori", kategori);
                        command.Parameters.AddWithValue("@ReceteGrami", receteGrami);
                        //command.Parameters.AddWithValue("ReceteAdı", receteAdi);

                        try
                        {
                            connection.Open();
                            command.ExecuteNonQuery();
                            return ("Kayıt Başarılı");
                        }
                        catch (Exception ex)
                        {
                            return ("Bir hata oluştu" + ex.Message);
                        }
                    }

                }
            }
        }

        public async Task<List<RecetelerModel>> ReceteGoster(int KullaniciId, string kategori)
        {
            string query = @"
                    SELECT  
                        r.ReceteId,                                  
                        m.MenuId, 
                        m.MenuAdi, 
                        m.ToplamMaliyet, 
                        u.UrunId, 
                        u.UrunAdi, 
                        u.AlisFiyati, 
                        u.Stok, 
                        r.Kategori, 
                        r.ReceteGrami
                    FROM 
                        Receteler r
                    JOIN 
                        Menuler m ON r.MenuId = m.MenuId
                    JOIN 
                        Urunler u ON r.UrunId = u.UrunId
                    WHERE 
                        r.KullaniciId = @KullaniciId
                    AND 
                        r.Kategori = @Kategori;";

            var receteler = new List<RecetelerModel>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        // Parametreleri ekliyoruz
                        command.Parameters.AddWithValue("@KullaniciId", KullaniciId);
                        command.Parameters.AddWithValue("@Kategori", kategori);

                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var recete = new RecetelerModel
                                {
                                    ReceteId = reader.GetInt32(0),
                                    MenuId = reader.GetInt32(1),
                                    MenuAdi = reader.GetString(2),

                                    // NULL kontrolü yaparak değerleri alıyoruz
                                    ToplamMaliyet = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                                    UrunId = reader.GetInt32(4),
                                    UrunAdi = reader.GetString(5),

                                    // NULL kontrolü yaparak değerleri alıyoruz
                                    AlisFiyati = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6),
                                    Stok = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),

                                    // Kategori null olabileceği için kontrol ekliyoruz
                                    Kategori = reader.IsDBNull(8) ? null : reader.GetString(8),

                                    // ReceteGrami sütununda da null kontrolü ekledik
                                    ReceteGrami = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9)
                                };

                                receteler.Add(recete);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda loglama yapılabilir, burada sadece kullanıcıya mesaj veriyoruz
                receteler.Add(new RecetelerModel
                {
                    MenuId = 0,
                    UrunId = 0,
                    Kategori = $"Hata: {ex.Message}",
                    ReceteGrami = 0,
                });
            }

            return receteler;
        }

        public string ReceteSil(int urunId, int kullaniciId, int receteId, int menuId, string menuAdi)
        {
            string deleteRecetelerQuery = "DELETE FROM Receteler WHERE UrunId=@UrunId AND ReceteId=@ReceteId AND KullaniciId=@KullaniciId";
            string checkIfMenuUsedQuery = "SELECT COUNT(*) FROM Receteler WHERE MenuId = @MenuId";
            string deleteMenulerQuery = "DELETE FROM Menuler WHERE MenuId=@MenuId AND KullaniciId=@KullaniciId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();

                    // 1. Receteler tablosundaki ilişkili kaydı sil
                    using (SqlCommand deleteReceteler = new SqlCommand(deleteRecetelerQuery, connection))
                    {
                        deleteReceteler.Parameters.AddWithValue("@UrunId", urunId);
                        deleteReceteler.Parameters.AddWithValue("@ReceteId", receteId);
                        deleteReceteler.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        deleteReceteler.ExecuteNonQuery();
                    }

                    // 2. Menü kullanılmıyorsa, yani Receteler tablosunda bağlı kayıt yoksa, Menuler tablosundan menüyü sil
                    using (SqlCommand checkIfMenuUsed = new SqlCommand(checkIfMenuUsedQuery, connection))
                    {
                        checkIfMenuUsed.Parameters.AddWithValue("@MenuId", menuId);
                        int count = (int)checkIfMenuUsed.ExecuteScalar();

                        // Eğer menü kullanılmıyorsa, menüyü sil
                        if (count == 0)
                        {
                            using (SqlCommand deleteMenuler = new SqlCommand(deleteMenulerQuery, connection))
                            {
                                deleteMenuler.Parameters.AddWithValue("@MenuId", menuId);
                                deleteMenuler.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                                deleteMenuler.ExecuteNonQuery();
                            }
                        }
                    }

                    return "Menü ve ilgili reçeteler başarıyla silindi.";
                }
                catch (Exception ex)
                {
                    return $"Bir hata oluştu: {ex.Message}";
                }
            }
        }
























    }
}
