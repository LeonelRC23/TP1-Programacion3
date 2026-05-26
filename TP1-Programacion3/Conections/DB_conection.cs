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
        public static MySqlConnection GetConnection()
        {
            string connectionString = "Server=localhost; Database=ElectrodomesticosDB; User=root; Password=admin";
            return new MySqlConnection(connectionString);
        }
    }
}
