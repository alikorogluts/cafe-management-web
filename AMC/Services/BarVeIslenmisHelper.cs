using AMC.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.Data.SqlClient;

namespace AMC.Services
{
    public class BarVeIslenmisHelper
    {

        private readonly string _connectionString;
       
        public BarVeIslenmisHelper(IOptions<DatabaseSettings> settings)
        {

            _connectionString = settings.Value.DefaultConnection;
        }


        public void UpdateMenuTotalCost(string inputMenuAdi, int kullaniciID)
        {
            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("UpdateMenuTotalCost", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Correct the parameters
                    command.Parameters.AddWithValue("@p_MenuAdi", inputMenuAdi); // Menu name
                    command.Parameters.AddWithValue("@p_KullaniciId", kullaniciID); // User ID

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }




        public int IslenmisReceteProcedure(string inputReceteAdi, int kullaniciId, string kategori)
        {
            int outputMenuId = 0;

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("IslenmisReceteProcedure", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Giriş parametresi
                    command.Parameters.AddWithValue("@inputReceteAdi", inputReceteAdi);
                    command.Parameters.AddWithValue("@inputKategori", kategori);
                    command.Parameters.AddWithValue("@inputKullaniciId", kullaniciId);


                    // Çıkış parametresi
                    SqlParameter outputParam = new SqlParameter("@outputUrunId", SqlDbType.Int)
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


        public string IslenmisReceteSil(int urunId, int kullaniciId, int receteId, int menuId, string menuAdi)
        {
            string deleteRecetelerQuery = "DELETE FROM Receteler WHERE UrunId = @UrunId AND ReceteId = @ReceteId AND KullaniciId = @KullaniciId";
            string checkIfMenuUsedQuery = "SELECT COUNT(*) FROM Receteler WHERE MenuId = @MenuId";
            string deleteMenulerQuery = "DELETE FROM Menuler WHERE MenuId = @MenuId AND KullaniciId = @KullaniciId";
            string deleteUrunlerQuery = "DELETE FROM Urunler WHERE UrunAdi = @MenuAdi AND Islenmismi = '1'";
            string checkUrunIdQuery = "SELECT UrunId FROM Urunler WHERE UrunAdi = @MenuAdi AND Islenmismi = '1'";
            //string checkMutfakKontrol = "SELECT COUNT(*) FROM Receteler WHERE  MenuId = @MenuId AND KullaniciId = @KullaniciId AND Kategori = 'Mutfak' ";
            string deleteMutfakUrunlerQuery = "DELETE FROM Receteler WHERE MenuId = @MenuId AND KullaniciId = @KullaniciId AND Kategori = 'Mutfak' AND UrunId = @UrunId";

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
                   // using (SqlCommand mutfakSonUrunKontrol = new SqlCommand(checkMutfakKontrol, connection)) { }

                    // 2. Menü kullanılmıyorsa, yani Receteler tablosunda bağlı kayıt yoksa, Menuler tablosundan menüyü sil
                    using (SqlCommand checkIfMenuUsed = new SqlCommand(checkIfMenuUsedQuery, connection))
                    {
                        checkIfMenuUsed.Parameters.AddWithValue("@MenuId", menuId);
                        int count = (int)checkIfMenuUsed.ExecuteScalar();

                        if (count == 0)
                        {
                            // Menü kullanılmıyorsa sil
                            using (SqlCommand deleteMenuler = new SqlCommand(deleteMenulerQuery, connection))
                            {
                                deleteMenuler.Parameters.AddWithValue("@MenuId", menuId);
                                deleteMenuler.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                                deleteMenuler.ExecuteNonQuery();
                            }

                            // 4. Eğer "Mutfak" kategorisindeki ürünler varsa, onları sil
                            using (SqlCommand checkUrunIdCommand = new SqlCommand(checkUrunIdQuery, connection))
                            {
                                checkUrunIdCommand.Parameters.AddWithValue("@MenuAdi", menuAdi);
                                object urunIdObj = checkUrunIdCommand.ExecuteScalar();

                                if (urunIdObj != null)
                                {
                                    int mutfakUrunId = Convert.ToInt32(urunIdObj);

                                    using (SqlCommand deleteMutfakUrunler = new SqlCommand(deleteMutfakUrunlerQuery, connection))
                                    {
                                        deleteMutfakUrunler.Parameters.AddWithValue("@MenuId", menuId);
                                        deleteMutfakUrunler.Parameters.AddWithValue("@KullaniciId", kullaniciId);
                                        deleteMutfakUrunler.Parameters.AddWithValue("@UrunId", mutfakUrunId);
                                        deleteMutfakUrunler.ExecuteNonQuery();
                                    }
                                }
                            }


                            // 3. Urunler tablosunda "Islenmis" kategorisindeki aynı isme sahip ürünü sil
                            using (SqlCommand deleteUrunler = new SqlCommand(deleteUrunlerQuery, connection))
                            {
                                deleteUrunler.Parameters.AddWithValue("@MenuAdi", menuAdi);
                                deleteUrunler.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Menü hâlâ kullanılıyorsa, maliyeti güncelle
                            UpdateMenuTotalCost(menuAdi, kullaniciId);
                        }
                    }

                   

                    return "Menü ve ilgili reçeteler başarıyla silindi, ve eşleşen ürünler silindi.";
                }
                catch (SqlException ex)
                {
                    // SQL hatalarını detaylı olarak loglayabilirsiniz
                    return $"Bir SQL hatası oluştu: {ex.Message}";
                }
                catch (Exception ex)
                {
                    // Genel hata yakalama
                    return $"Bir hata oluştu: {ex.Message}";
                }
            }

        }











    }
}
