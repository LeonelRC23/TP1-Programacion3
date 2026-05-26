using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace TP1_Programacion3.Conections
{

    internal static class DB_Conexion
    {

        private static readonly string connectionString =
        "Server=localhost;" +
        "Database=electrodomesticosdb;" +
        "User=root;" +
        "Password=Just99styles;";


        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
        public static void VerifyConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    Console.WriteLine("Conexion a la DB exitosa.");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error connecting to DB: " + ex.Message);
                Console.ReadKey();
            }
        }
    }
}
