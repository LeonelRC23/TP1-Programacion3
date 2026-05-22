using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace TP1_Programacion3.Conections
{
    internal class DB_conection
    {
        static string connectionString = "Server=localhost; Database=ElectrodomesticosDB; User=root; Password=admin";
        static MySqlConnection connection = new MySqlConnection(connectionString);
        public static void DBconnectionOpen()
        {
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public static void DBconnectionClose()
        {
            connection.Close();
        }
    }
}
