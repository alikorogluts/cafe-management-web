using AMC.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Data.SqlClient;


namespace AMC.Services
{
    public class UrunHelperDb
    {



        bool urunVarMi = false;
        string kontrolQuery = "SELECT COUNT(*) FROM Urunler WHERE UrunAdi = @UrunAdi AND KullaniciId = @KullaniciId";
        private readonly string _connectionString;

        public UrunHelperDb(IOptions<DatabaseSettings> settings)
        {

            _connectionString = settings.Value.DefaultConnection;
        }



        public string urunEkle(string urunAd, decimal alisFiyat, int stok, int kullaniciID)
        {
            string query = "INSERT INTO Urunler (UrunAdi, AlisFiyati, Stok, KullaniciId) VALUES (@UrunAdi, @AlisFiyati, @Stok, @KullaniciId)";


            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand kontrol = new SqlCommand(kontrolQuery, connection))
                {
                    kontrol.Parameters.AddWithValue("@UrunAdi", urunAd);
                    kontrol.Parameters.AddWithValue("@KullaniciId", kullaniciID);

                    connection.Open();
                    int sayi = (int)kontrol.ExecuteScalar();
                    urunVarMi = sayi > 0;
                    connection.Close();

                }


                if (urunVarMi)
                {
                    return ("Bu ürün daha önce eklenmiş.");
                }
                else
                {
                    // Ürün ekleme işlemi

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UrunAdi", urunAd);
                        command.Parameters.AddWithValue("@AlisFiyati", alisFiyat);
                        command.Parameters.AddWithValue("@Stok", stok);
                        command.Parameters.AddWithValue("@KullaniciId", kullaniciID);

                        try
                        {
                            connection.Open();
                            command.ExecuteNonQuery();
                            connection.Close();
                            return ("Kayıt Başarılı");

                        }
                        catch (Exception ex)
                        {
                            return ("Bir hata oluştu: " + ex.Message);
                        }
                    }
                }



            }
        }

        public async Task<List<UrunlerModel>> UrunGoster(int KullaniciId, string kosul)
        {
            string query = "SELECT UrunAdi, AlisFiyati, Stok ,UrunId FROM Urunler WHERE KullaniciId=@KullaniciId " + kosul;
            var urunler = new List<UrunlerModel>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@KullaniciId", KullaniciId);
                        await connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var urun = new UrunlerModel
                                {
                                    urunler = reader.GetString(0),
                                    // AlisFiyati NULL ise 0 döndür
                                    ucret = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1),
                                    // Stok NULL ise 0 döndür
                                    kilogram = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                                    urunId = reader.GetInt32(3)
                                };
                                urunler.Add(urun);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda loglama yapılabilir, burada sadece kullanıcıya mesaj veriyoruz
                urunler.Add(new UrunlerModel
                {
                    urunler = $"Hata: {ex.Message}",
                    ucret = 0,
                    kilogram = 0
                });
            }

            return urunler;
        }


        public string UrunSil(int urunId, int kullaniciId)
        {
            string checkReceteDependencyQuery = @"
    SELECT COUNT(*)
    FROM Receteler
    WHERE UrunId = @UrunId AND KullaniciId = @KullaniciId AND Kategori = 'Islenmis'";

            string checkIslenmisUsageQuery = @"
    SELECT COUNT(*)
    FROM Receteler AS R1
    INNER JOIN Receteler AS R2 ON R1.UrunId = R2.UrunId
    WHERE R1.Kategori = 'Islenmis' AND R2.UrunId = @UrunId AND R2.KullaniciId = @KullaniciId";

            string deleteRecetelerQuery = "DELETE FROM Receteler WHERE UrunId = @UrunId AND KullaniciId = @KullaniciId";

            string updateMenuCostsQuery = @"
    UPDATE Menuler
    SET ToplamMaliyet = (
        SELECT ISNULL(SUM(
            CASE WHEN Urunler.Stok > 0 THEN Urunler.AlisFiyati / Urunler.Stok * Receteler.ReceteGrami
            ELSE 0 END
        ), 0)
        FROM Receteler
        INNER JOIN Urunler ON Receteler.UrunId = Urunler.UrunId
        WHERE Receteler.MenuId = Menuler.MenuId
    )
    WHERE MenuId IN (
        SELECT DISTINCT MenuId
        FROM Receteler
        WHERE UrunId = @UrunId AND KullaniciId = @KullaniciId
    )";

            string deleteMenuQuery = "DELETE FROM Menuler WHERE MenuId IN (SELECT DISTINCT MenuId FROM Receteler WHERE UrunId = @UrunId AND KullaniciId = @KullaniciId)";

            string deleteUrunlerQuery = "DELETE FROM Urunler WHERE UrunId = @UrunId AND KullaniciId = @KullaniciId";
            int usageCount=0;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();

                    // 1. İşlenmiş reçetenin başka bir reçetede kullanılıp kullanılmadığını kontrol et
                    using (SqlCommand checkDependencyCommand = new SqlCommand(checkReceteDependencyQuery, connection))
                    {
                        checkDependencyCommand.Parameters.AddWithValue("@UrunId", urunId);
                        checkDependencyCommand.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        int islenmisCount = (int)checkDependencyCommand.ExecuteScalar();

                        if (islenmisCount > 0)
                        {
                            using (SqlCommand checkUsageCommand = new SqlCommand(checkIslenmisUsageQuery, connection))
                            {
                                checkUsageCommand.Parameters.AddWithValue("@UrunId", urunId);
                                checkUsageCommand.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                                 usageCount = (int)checkUsageCommand.ExecuteScalar();

                               
                            }
                        }
                    }

                    // 2. Receteler tablosundan bu ürünü kullanan kayıtları sil
                    using (SqlCommand deleteRecetelerCommand = new SqlCommand(deleteRecetelerQuery, connection))
                    {
                        deleteRecetelerCommand.Parameters.AddWithValue("@UrunId", urunId);
                        deleteRecetelerCommand.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        deleteRecetelerCommand.ExecuteNonQuery();
                    }

                    // 3. Menüler tablosundaki maliyetleri güncelle
                    using (SqlCommand updateMenuCostsCommand = new SqlCommand(updateMenuCostsQuery, connection))
                    {
                        updateMenuCostsCommand.Parameters.AddWithValue("@UrunId", urunId);
                        updateMenuCostsCommand.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        updateMenuCostsCommand.ExecuteNonQuery();
                    }
                    if (usageCount > 0)
                    {
                        // 4. Menüler tablosundan menüleri sil
                        using (SqlCommand deleteMenuCommand = new SqlCommand(deleteMenuQuery, connection))
                        {
                            deleteMenuCommand.Parameters.AddWithValue("@UrunId", urunId);
                            deleteMenuCommand.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                            deleteMenuCommand.ExecuteNonQuery();
                        }
                        //return "İşlenmiş reçete başka bir reçetede kullanılıyor. Önce bağlı reçeteleri silmelisiniz.";
                    }



                    // 5. Urunler tablosundan ürünü sil
                    using (SqlCommand deleteUrunlerCommand = new SqlCommand(deleteUrunlerQuery, connection))
                    {
                        deleteUrunlerCommand.Parameters.AddWithValue("@UrunId", urunId);
                        deleteUrunlerCommand.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        deleteUrunlerCommand.ExecuteNonQuery();
                    }

                    return "Ürün ve ilişkili tüm kayıtlar başarıyla silindi.";
                }
                catch (SqlException ex)
                {
                    return $"Bir SQL hatası oluştu: {ex.Message}";
                }
                catch (Exception ex)
                {
                    return $"Bir hata oluştu: {ex.Message}";
                }
            }
        }

    }
}
