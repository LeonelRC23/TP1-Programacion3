//❌ using TP1_Programacion3.Classes;

//Current:
//User adds product → C# list → lost on close

//✅ Should be:
//User adds product → INSERT into DB → query DB to get the list

//// ❌ Storing in memory lists
//if (branchSelected == 1)
//    Program.productsListCentro.Add(newTv);
//else if (branchSelected == 2)
//    Program.productsListNorte.Add(newTv);


//1.Insert the product

//    // After collecting all inputs:
//Televisor newTv = new Televisor(nombre, precio, stock, pulgadas, tipoPantalla);
//newTv.SaveToDB(branchSelected); // INSERT into Producto + Televisor tables

//// example of SaveToDB method:
//// Inserts into Producto table, returns the generated IdProducto
//protected int SaveBaseToDB(int idSucursal)
//{
//    int newId = 0;

//    using (MySqlConnection connection = DB_Conexion.GetConnection())
//    {
//        connection.Open();
//        string query = @"
//            INSERT INTO Producto (Codigo, Nombre, Precio, Stock, TipoProducto, IdSucursal)
//            VALUES (@codigo, @nombre, @precio, @stock, @tipoProducto, @idSucursal);
//            SELECT LAST_INSERT_ID();";

//        using (MySqlCommand cmd = new MySqlCommand(query, connection))
//        {
//            cmd.Parameters.AddWithValue("@codigo", this.Codigo);
//            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
//            cmd.Parameters.AddWithValue("@precio", this.Precio);
//            cmd.Parameters.AddWithValue("@stock", this.Stock);
//            cmd.Parameters.AddWithValue("@tipoProducto", this.TipoProducto);
//            cmd.Parameters.AddWithValue("@idSucursal", idSucursal);

//            newId = Convert.ToInt32(cmd.ExecuteScalar());
//            this.IdProducto = newId; // save it back to the object
//        }
//    }

//    return newId; // child classes need this to insert into their own table
//}
//Then each subclass implements SaveToDB:

//televisor.cs:   
//public override void SaveToDB(int idSucursal)
//{
//    int id = SaveBaseToDB(idSucursal); // insert into Producto first

//    using (MySqlConnection connection = DB_Conexion.GetConnection())
//    {
//        connection.Open();
//        string query = @"
//            INSERT INTO Televisor (IdProducto, Pulgadas, TipoPantalla)
//            VALUES (@idProducto, @pulgadas, @tipoPantalla)";

//        using (MySqlCommand cmd = new MySqlCommand(query, connection))
//        {
//            cmd.Parameters.AddWithValue("@idProducto", id);
//            cmd.Parameters.AddWithValue("@pulgadas", this.Pulgadas);
//            cmd.Parameters.AddWithValue("@tipoPantalla", this.TipoPantalla);
//            cmd.ExecuteNonQuery();
//        }
//    }
//}

//Heladera.cs:
//public override void SaveToDB(int idSucursal)
//{
//    int id = SaveBaseToDB(idSucursal);

//    using (MySqlConnection connection = DB_Conexion.GetConnection())
//    {
//        connection.Open();
//        string query = @"
//            INSERT INTO Heladera (IdProducto, CapacidadLitros, Tipo)
//            VALUES (@idProducto, @capacidad, @tipo)";

//        using (MySqlCommand cmd = new MySqlCommand(query, connection))
//        {
//            cmd.Parameters.AddWithValue("@idProducto", id);
//            cmd.Parameters.AddWithValue("@capacidad", this.CapacidadLitros);
//            cmd.Parameters.AddWithValue("@tipo", this.Tipo);
//            cmd.ExecuteNonQuery();
//        }
//    }
//}

//// Abstract — each subclass must implement its own
//public abstract void SaveToDB(int idSucursal);

//2.Query products per branch when you need to display 

//// Instead of Program.productsListCentro, query the DB:
//List<Producto> productos = Producto.GetByBranch(branchSelected);

//public static void GetByBranch(int idSucursal)
//{
//    using (MySqlConnection connection = DB_Conexion.GetConnection())
//    {
//        connection.Open();
//        string query = @"
//            SELECT p.IdProducto, p.Nombre, p.Precio, p.Stock, p.TipoProducto,
//                   t.Pulgadas, t.TipoPantalla,
//                   h.CapacidadLitros, h.Tipo AS TipoHeladera,
//                   l.CargaKg, l.Tipo AS TipoLavarropas
//            FROM Producto p
//            LEFT JOIN Televisor t ON p.IdProducto = t.IdProducto
//            LEFT JOIN Heladera h ON p.IdProducto = h.IdProducto
//            LEFT JOIN Lavarropas l ON p.IdProducto = l.IdProducto
//            WHERE p.IdSucursal = @idSucursal";

//        using (MySqlCommand cmd = new MySqlCommand(query, connection))
//        {
//            cmd.Parameters.AddWithValue("@idSucursal", idSucursal);

//            using (MySqlDataReader reader = cmd.ExecuteReader())
//            {
//                while (reader.Read())
//                {
//                    Console.WriteLine($"Codigo: {reader["IdProducto"]}");
//                    Console.WriteLine($"Nombre: {reader["Nombre"]}");
//                    Console.WriteLine($"Precio: {reader["Precio"]}");
//                    Console.WriteLine($"Stock: {reader["Stock"]}");

//                    // Print specs depending on type
//                    switch (reader["TipoProducto"].ToString())
//                    {
//                        case "Televisor":
//                            Console.WriteLine($"Pulgadas: {reader["Pulgadas"]}");
//                            Console.WriteLine($"Tipo de pantalla: {reader["TipoPantalla"]}");
//                            break;
//                        case "Heladera":
//                            Console.WriteLine($"Capacidad: {reader["CapacidadLitros"]} litros");
//                            Console.WriteLine($"Tipo: {reader["TipoHeladera"]}");
//                            break;
//                        case "Lavarropas":
//                            Console.WriteLine($"Carga: {reader["CargaKg"]} kg");
//                            Console.WriteLine($"Tipo: {reader["TipoLavarropas"]}");
//                            break;
//                    }

//                    Console.WriteLine("------------------------------");
//                }
//            }
//        }
//    }
//}

//// ❌ Old
//sucursal.showProducts();

//// ✅ New
//Producto.GetByBranch(branchSelected);