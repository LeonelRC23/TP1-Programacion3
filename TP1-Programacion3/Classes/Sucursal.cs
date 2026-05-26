using System;
using MySql.Data.MySqlClient;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Classes
{
    internal class Sucursal
    {
        private int IdSucursal;
        //private string Name;

        public Sucursal(int idSucursal)
        {
            this.IdSucursal = idSucursal;
            //this.Name = name;
        }

        public void showProducts()
        {
            using (MySqlConnection connection = DB_conection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                        SELECT p.IdProducto, p.Codigo, p.Nombre, p.Precio, p.Stock, p.TipoProducto, 
                               t.Pulgadas, t.TipoPantalla, 
                               h.CapacidadLitros, h.Tipo AS TipoHeladera, 
                               l.CargaKg, l.Tipo AS TipoLavarropas
                        FROM producto p
                        LEFT JOIN televisor t ON p.IdProducto = t.IdProducto
                        LEFT JOIN heladera h ON p.IdProducto = h.IdProducto
                        LEFT JOIN lavarropas l ON p.IdProducto = l.IdProducto
                        WHERE p.IdSucursal = @IdSucursal";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@IdSucursal", this.IdSucursal);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hayProductos = false;

                            while (reader.Read())
                            {
                                hayProductos = true;
                                int idProducto = Convert.ToInt32(reader["IdProducto"]);
                                int codigo = Convert.ToInt32(reader["Codigo"]);
                                string nombre = reader["Nombre"].ToString();
                                decimal precio = Convert.ToDecimal(reader["Precio"]);
                                int stock = Convert.ToInt32(reader["Stock"]);
                                string tipoProducto = reader["TipoProducto"].ToString();

                                Producto productoActual = null;

                                if (tipoProducto == "Televisor")
                                {
                                    int pulgadas = Convert.ToInt32(reader["Pulgadas"]);
                                    string tipoPantalla = reader["TipoPantalla"].ToString();

                                    productoActual = new Televisor(codigo, nombre, precio, stock, pulgadas, tipoPantalla, this.IdSucursal);
                                    productoActual.SetId(idProducto); 
                                }
                                else if (tipoProducto == "Heladera")
                                {
                                    int capacidad = Convert.ToInt32(reader["CapacidadLitros"]);
                                    string tipoHeladera = reader["TipoHeladera"].ToString();

                                    productoActual = new Heladera(codigo, nombre, precio, stock, capacidad, tipoHeladera, this.IdSucursal);
                                    productoActual.SetId(idProducto);
                                }
                                else if (tipoProducto == "Lavarropas")
                                {
                                    int carga = Convert.ToInt32(reader["CargaKg"]);
                                    string tipoLavarropas = reader["TipoLavarropas"].ToString();

                                    productoActual = new Lavarropas(codigo, nombre, precio, stock, carga, tipoLavarropas, this.IdSucursal);
                                    productoActual.SetId(idProducto);
                                }

                                if (productoActual != null)
                                {
                                    Console.WriteLine($"ID BD: {productoActual.GetId()} | Código: {codigo}");
                                    Console.WriteLine($"Nombre: {productoActual.GetName()}");
                                    Console.WriteLine($"Precio: ${productoActual.GetPrice()}");
                                    Console.WriteLine($"Stock: {productoActual.GetStock()}");
                                    Console.WriteLine(productoActual.getSpecs());
                                    Console.WriteLine("------------------------------");
                                }
                            }

                            if (!hayProductos)
                            {
                                Console.WriteLine("No hay productos registrados en esta sucursal actualmente.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError al obtener productos de la base de datos: {ex.Message}");
                }
            }
        }
    }
}