using System;
using MySql.Data.MySqlClient;
using System.Threading;
using TP1_Programacion3.Classes;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3.Views
{
    public static class Sale_Product
    {
        public static void SaleView(int branchOption)
        {
            Console.Clear();
            Console.WriteLine("=== PRODUCTOS DISPONIBLES ===");
            Sucursal newSucursal = new Sucursal(branchOption);
            newSucursal.showProducts();
            Console.WriteLine("=== REALIZAR VENTA ===");
            Console.WriteLine("Ingrese el ID del producto a vender:");
            Console.Write("R: ");

            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("ID no válido, volviendo al menú.");
                Thread.Sleep(1500);
                return;
            }

            Producto productoEncontrado = null;

            using (MySqlConnection connection = DB_conection.GetConnection())
            {
                connection.Open();

                string queryBusqueda = "SELECT * FROM producto WHERE IdProducto = @idProducto AND IdSucursal = @idSucursal";
                using (MySqlCommand cmdBusqueda = new MySqlCommand(queryBusqueda, connection))
                {
                    cmdBusqueda.Parameters.AddWithValue("@idProducto", productId);
                    cmdBusqueda.Parameters.AddWithValue("@idSucursal", branchOption);

                    using (MySqlDataReader reader = cmdBusqueda.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int codigo = Convert.ToInt32(reader["Codigo"]);
                            string nombre = reader["Nombre"].ToString();
                            decimal precio = Convert.ToDecimal(reader["Precio"]);
                            int stock = Convert.ToInt32(reader["Stock"]);
                            string tipo = reader["TipoProducto"].ToString();

                            if (tipo == "Televisor")
                                productoEncontrado = new Televisor(codigo, nombre, precio, stock, 0, "", branchOption);
                            else if (tipo == "Heladera")
                                productoEncontrado = new Heladera(codigo, nombre, precio, stock, 0, "", branchOption);
                            else if (tipo == "Lavarropas")
                                productoEncontrado = new Lavarropas(codigo, nombre, precio, stock, 0, "", branchOption);

                            if (productoEncontrado != null)
                            {
                                productoEncontrado.SetId(productId);
                            }
                        }
                    }
                }

                if (productoEncontrado == null)
                {
                    Console.WriteLine("\nProducto no encontrado en esta sucursal.");
                    Thread.Sleep(1500);
                    return;
                }

                Console.WriteLine($"\nProducto: {productoEncontrado.GetName()} | Stock disponible: {productoEncontrado.GetStock()}");

                Console.WriteLine("\nIngrese la cantidad a vender:");
                Console.Write("R: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.WriteLine("Cantidad no válida (debe ser mayor a 0).");
                    Thread.Sleep(1500);
                    return;
                }

                if (quantity > productoEncontrado.GetStock())
                {
                    Console.WriteLine("\nLa cantidad a vender supera el stock existente.");
                    Thread.Sleep(1500);
                    return;
                }

                Console.WriteLine("\nElija el método de pago:");
                Console.WriteLine("1- Efectivo.");
                Console.WriteLine("2- 6 cuotas sin interés.");
                Console.WriteLine("3- 12 cuotas con interés.");
                Console.Write("R: ");

                if (!int.TryParse(Console.ReadLine(), out int paymentOption) || paymentOption < 1 || paymentOption > 3)
                {
                    Console.WriteLine("Opción no válida.");
                    Thread.Sleep(1500);
                    return;
                }

                var result = productoEncontrado.CalculateFinalPrice(quantity, paymentOption);

                if (result.Item2 == 0)
                {
                    Console.WriteLine("\nLa venta no se realizó.");
                    Thread.Sleep(1500);
                    return;
                }

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string queryTransaccion = @"
                            INSERT INTO venta (Fecha, IdSucursal) VALUES (NOW(), @idSucursal);
                            
                            INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioUnitario) 
                            VALUES (LAST_INSERT_ID(), @idProducto, @cantidad, @precioUnitario);
                            
                            UPDATE producto SET Stock = Stock - @cantidad WHERE IdProducto = @idProducto;
                        ";

                        using (MySqlCommand cmd = new MySqlCommand(queryTransaccion, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@idSucursal", branchOption);
                            cmd.Parameters.AddWithValue("@idProducto", productoEncontrado.GetId());
                            cmd.Parameters.AddWithValue("@cantidad", quantity);
                            cmd.Parameters.AddWithValue("@precioUnitario", result.Item2);

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        Console.WriteLine("\n¡La venta se realizó con éxito! El stock ha sido actualizado.");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"\nError crítico, la venta fue cancelada: {ex.Message}");
                    }
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}