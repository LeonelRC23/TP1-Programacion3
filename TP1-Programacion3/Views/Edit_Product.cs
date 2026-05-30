using System;
using System.Threading;
using MySql.Data.MySqlClient;
using TP1_Programacion3.Classes;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Views
{
    internal class Edit_Product
    {
        public static void EditProductView(int branchSelected)
        {
            Console.Clear();
            Console.WriteLine("=== EDITAR PRODUCTO ===");

            Sucursal newSucursal = new Sucursal(branchSelected);
            newSucursal.showProducts();

            Console.WriteLine("\nIngrese el ID del producto que desea editar:");
            Console.Write("R: ");

            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("ID de producto no válido, volviendo al menú anterior.");
                Thread.Sleep(1500);
                return;
            }

            using (MySqlConnection connection = DB_conection.GetConnection())
            {
                connection.Open();
                string tipoProducto = "";
                string queryCheck = "SELECT TipoProducto FROM producto WHERE IdProducto = @id AND IdSucursal = @sucursal";

                using (MySqlCommand cmdCheck = new MySqlCommand(queryCheck, connection))
                {
                    cmdCheck.Parameters.AddWithValue("@id", productId);
                    cmdCheck.Parameters.AddWithValue("@sucursal", branchSelected);

                    using (MySqlDataReader reader = cmdCheck.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tipoProducto = reader["TipoProducto"].ToString();
                        }
                        else
                        {
                            Console.WriteLine("\nEl producto no existe o no pertenece a esta sucursal.");
                            Thread.Sleep(1500);
                            return;
                        }
                    }
                }

                Console.Clear();
                Console.WriteLine($"=== EDITANDO {tipoProducto.ToUpper()} (ID: {productId}) ===");

                Console.WriteLine("\nIngrese el nuevo nombre del producto:");
                Console.Write("R: ");
                string nuevoNombre = Console.ReadLine();

                Console.WriteLine("\nIngrese el nuevo precio:");
                Console.Write("R: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal nuevoPrecio))
                {
                    Console.WriteLine("Precio no válido.");
                    Thread.Sleep(1500); return;
                }

                Console.WriteLine("\nIngrese el nuevo stock:");
                Console.Write("R: ");
                if (!int.TryParse(Console.ReadLine(), out int nuevoStock))
                {
                    Console.WriteLine("Stock no válido.");
                    Thread.Sleep(1500); return;
                }

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string queryUpdateProd = @"
                            UPDATE producto 
                            SET Nombre = @Nombre, Precio = @Precio, Stock = @Stock 
                            WHERE IdProducto = @IdProducto";

                        using (MySqlCommand cmdUpdateProd = new MySqlCommand(queryUpdateProd, connection, transaction))
                        {
                            cmdUpdateProd.Parameters.AddWithValue("@Nombre", nuevoNombre);
                            cmdUpdateProd.Parameters.AddWithValue("@Precio", nuevoPrecio);
                            cmdUpdateProd.Parameters.AddWithValue("@Stock", nuevoStock);
                            cmdUpdateProd.Parameters.AddWithValue("@IdProducto", productId);
                            cmdUpdateProd.ExecuteNonQuery();
                        }

                        if (tipoProducto == "Televisor")
                        {
                            Console.WriteLine("\nIngrese las nuevas pulgadas:");
                            Console.Write("R: ");
                            int nuevasPulgadas = int.Parse(Console.ReadLine());

                            Console.WriteLine("\nIngrese el nuevo tipo de pantalla:");
                            Console.Write("R: ");
                            string nuevoTipoPantalla = Console.ReadLine();

                            string queryTv = "UPDATE televisor SET Pulgadas = @Pulgadas, TipoPantalla = @TipoPantalla WHERE IdProducto = @IdProducto";
                            using (MySqlCommand cmdTv = new MySqlCommand(queryTv, connection, transaction))
                            {
                                cmdTv.Parameters.AddWithValue("@Pulgadas", nuevasPulgadas);
                                cmdTv.Parameters.AddWithValue("@TipoPantalla", nuevoTipoPantalla);
                                cmdTv.Parameters.AddWithValue("@IdProducto", productId);
                                cmdTv.ExecuteNonQuery();
                            }
                        }
                        else if (tipoProducto == "Heladera")
                        {
                            Console.WriteLine("\nIngrese la nueva capacidad en litros:");
                            Console.Write("R: ");
                            int nuevaCapacidad = int.Parse(Console.ReadLine());

                            Console.WriteLine("\nIngrese el nuevo tipo de heladera:");
                            Console.Write("R: ");
                            string nuevoTipoH = Console.ReadLine();

                            string queryHeladera = "UPDATE heladera SET CapacidadLitros = @Capacidad, Tipo = @Tipo WHERE IdProducto = @IdProducto";
                            using (MySqlCommand cmdH = new MySqlCommand(queryHeladera, connection, transaction))
                            {
                                cmdH.Parameters.AddWithValue("@Capacidad", nuevaCapacidad);
                                cmdH.Parameters.AddWithValue("@Tipo", nuevoTipoH);
                                cmdH.Parameters.AddWithValue("@IdProducto", productId);
                                cmdH.ExecuteNonQuery();
                            }
                        }
                        else if (tipoProducto == "Lavarropas")
                        {
                            Console.WriteLine("\nIngrese la nueva carga en Kg:");
                            Console.Write("R: ");
                            int nuevaCarga = int.Parse(Console.ReadLine());

                            Console.WriteLine("\nIngrese el nuevo tipo de lavarropas:");
                            Console.Write("R: ");
                            string nuevoTipoL = Console.ReadLine();

                            string queryLava = "UPDATE lavarropas SET CargaKg = @Carga, Tipo = @Tipo WHERE IdProducto = @IdProducto";
                            using (MySqlCommand cmdL = new MySqlCommand(queryLava, connection, transaction))
                            {
                                cmdL.Parameters.AddWithValue("@Carga", nuevaCarga);
                                cmdL.Parameters.AddWithValue("@Tipo", nuevoTipoL);
                                cmdL.Parameters.AddWithValue("@IdProducto", productId);
                                cmdL.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        Console.WriteLine("\n¡Producto actualizado correctamente en la base de datos!");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"\nError al actualizar el producto: {ex.Message}");
                    }
                }
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}