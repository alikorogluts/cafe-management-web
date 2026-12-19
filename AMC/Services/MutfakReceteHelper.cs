using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;

namespace AMC.Services
{
    public class MutfakReceteHelper
    {
        private readonly string _connectionString;

        public MutfakReceteHelper(IOptions<DatabaseSettings> settings)
        {

            _connectionString = settings.Value.DefaultConnection;
        }

        public decimal MutfakReceteProcedure(string MenuAdi, int kullaniciId)
        {
            decimal outputToplamMaliyet = 0;

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("MutfakReceteProcedure", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Giriş parametrelerini ekliyoruz
                    command.Parameters.AddWithValue("@inputMenuAdi", MenuAdi);
                    command.Parameters.AddWithValue("@inputKullaniciId", kullaniciId);

                    // @p_ToplamMaliyet parametresini OUTPUT olarak ekliyoruz
                    SqlParameter outputParam = new SqlParameter("@totalCost", SqlDbType.Decimal)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    connection.Open();
                    command.ExecuteNonQuery();

                    // Çıkış parametresini alıyoruz
                    outputToplamMaliyet = (decimal)outputParam.Value;
                }
            }

            return outputToplamMaliyet;
        }







    }
}
