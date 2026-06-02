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
            string connectionString = "Server=192.168.1.2; Database=electrodomesticosdb; User=alumno; Password=123456789"; //LeoDB
            //string connectionString = "Server=localhost; Database=electrodomesticosdb; User=root; Password=Just99styles"; //IgnacioDB
            return new MySqlConnection(connectionString);
        }
    }
}
