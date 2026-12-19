using AMC.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Data.SqlClient;



namespace AMC.Services
{
    public class SatilanUrunHacmiHelper
    {

        private readonly string _connectionString;

        public SatilanUrunHacmiHelper(IOptions<DatabaseSettings> settings)
        {

            _connectionString = settings.Value.DefaultConnection;
        }




        public async Task<List<MenulerModel>> MenuGoster(int KullaniciId)
        {
            string query = "SELECT MenuId, MenuAdi, ToplamMaliyet FROM Menuler WHERE KullaniciId=@KullaniciId";
            var menuler = new List<MenulerModel>();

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
                                var urun = new MenulerModel
                                {
                                    menuId = reader.GetInt32(0),
                                    menuAdi = reader.GetString(1),
                                    // Null kontrolü düzgün yapıldığından emin olun
                                    toplamMaliyet = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2)
                                };
                                menuler.Add(urun);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda loglama yapılabilir, burada sadece kullanıcıya mesaj veriyoruz
                menuler.Add(new MenulerModel
                {
                    menuAdi = $"Hata: {ex.Message}",
                    toplamMaliyet = 0
                });
            }

            return menuler;
        }



        public async Task<List<SatisModel>> GetAylikSatisDetaylari(int kullaniciId)
        {
            string query = @"
    SELECT 
        su.SatisId,
        su.KullaniciId,
        su.Adet,
        su.SatisFiyati,
        m.MenuAdi,
        m.ToplamMaliyet,
        (su.SatisFiyati * su.Adet) AS ToplamSatisFiyati,
        (m.ToplamMaliyet * su.Adet) AS ToplamMaliyetSatis,
        ((su.SatisFiyati * su.Adet) - (m.ToplamMaliyet * su.Adet)) AS KarZarar,
        CASE 
            WHEN (m.ToplamMaliyet * su.Adet) = 0 THEN 0
            ELSE ((su.SatisFiyati * su.Adet) - (m.ToplamMaliyet * su.Adet)) / (m.ToplamMaliyet * su.Adet) * 100 
        END AS KarZararOrani,
        FORMAT(s.SatisTarihi, 'yyyy-MM') AS SatisAy,
        SUM(su.Adet) AS ToplamAdet,
        SUM(su.SatisFiyati * su.Adet) AS ToplamSatisAy,
        SUM(m.ToplamMaliyet * su.Adet) AS ToplamMaliyetAy,
        SUM((su.SatisFiyati * su.Adet) - (m.ToplamMaliyet * su.Adet)) AS KarZararAy
    FROM 
        [maliyetDB].[dbo].[SatilanUrunler] su
    JOIN 
        [maliyetDB].[dbo].[Menuler] m ON su.MenuId = m.MenuId
    JOIN 
        [maliyetDB].[dbo].[Satislar] s ON su.SatisId = s.SatisId
    WHERE 
        su.KullaniciId = @KullaniciId
    GROUP BY 
        FORMAT(s.SatisTarihi, 'yyyy-MM'),
        su.SatisId,
        su.KullaniciId,
        su.Adet,
        su.SatisFiyati,
        m.MenuAdi,
        m.ToplamMaliyet,
        s.SatisTarihi
    ORDER BY 
        s.SatisTarihi DESC;";

            var satisAylar = new List<SatisModel>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var satis = new SatisModel
                                {
                                    SatisId = reader.GetInt32(0),
                                    KullaniciId = reader.GetInt32(1),
                                    Adet = reader.GetInt32(2),
                                    ToplamMaliyet = reader.IsDBNull(3) ? 0 : ConvertToDecimal(reader[3]),
                                    MenuAdi = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                    SatisFiyati = reader.IsDBNull(5) ? 0 : ConvertToDecimal(reader[5]),
                                    ToplamSatisFiyati = reader.IsDBNull(6) ? 0 : ConvertToDecimal(reader[6]),
                                    ToplamMaliyetSatis = reader.IsDBNull(7) ? 0 : ConvertToDecimal(reader[7]),
                                    KarZarar = reader.IsDBNull(8) ? 0 : ConvertToDecimal(reader[8]),
                                    KarZararOrani = reader.IsDBNull(9) ? 0 : ConvertToDecimal(reader[9]),
                                    SatisAy = reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                                    ToplamAdet = reader.IsDBNull(11) ? 0 : reader.GetInt32(11),
                                    ToplamSatisAy = reader.IsDBNull(12) ? 0 : ConvertToDecimal(reader[12]),
                                    ToplamMaliyetAy = reader.IsDBNull(13) ? 0 : ConvertToDecimal(reader[13]),
                                    KarZararAy = reader.IsDBNull(14) ? 0 : ConvertToDecimal(reader[14])
                                };


                                satisAylar.Add(satis);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                satisAylar.Add(new SatisModel
                {
                    MenuAdi = $"Hata: {ex.Message}",
                    ToplamMaliyet = 0
                });
            }

            return satisAylar;
        }

        private decimal ConvertToDecimal(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            if (decimal.TryParse(value.ToString(), out var result))
                return result;

            throw new InvalidCastException($"Unable to convert {value} to decimal.");
        }





        // Satislar tablosuna veri eklemek için
        public async Task<int> InsertSatislar(int KullaniciId)
        {
            string query = "INSERT INTO [maliyetDB].[dbo].[Satislar] (KullaniciId, SatisTarihi) " +
                           "VALUES (@KullaniciId, @SatisTarihi); " +
                           "SELECT SCOPE_IDENTITY();";  // En son eklenen satırın ID'sini döndürür

            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@KullaniciId", KullaniciId);
                        command.Parameters.AddWithValue("@SatisTarihi", DateTime.Now);

                        // SCOPE_IDENTITY() sonucu döndürülür
                        var result = await command.ExecuteScalarAsync();

                        // result'ı int'e dönüştür
                        int satisId = Convert.ToInt32(result);

                        return satisId;  // Eklenen satırın ID'si döndürülür
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting data into Satislar table: {ex.Message}");
                    return -1;  // Hata durumunda -1 döndürülebilir
                }
            }
        }


        // SatilanUrunler tablosuna veri eklemek için
        public async Task InsertSatilanUrunler(int SatisId, int MenuId, int KullaniciId, int Adet, decimal SatisFiyati)
        {
            string query = "INSERT INTO [maliyetDB].[dbo].[SatilanUrunler] ( SatisId,MenuId  ,KullaniciId, Adet, SatisFiyati) " +
                           "VALUES ( @SatisId, @MenuId, @KullaniciId, @Adet, @SatisFiyati)";

            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@SatisId", SatisId);
                        command.Parameters.AddWithValue("@MenuId", MenuId);
                        command.Parameters.AddWithValue("@KullaniciId", KullaniciId);
                        command.Parameters.AddWithValue("@Adet", Adet);
                        command.Parameters.AddWithValue("@SatisFiyati", SatisFiyati);

                        await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting data into SatilanUrunler table: {ex.Message}");
                }
            }


        }
    }
}

