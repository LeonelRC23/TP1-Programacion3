using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TP1_Programacion3.Classes;

namespace TP1_Programacion3.Views
{
    public static class Add_Product
    {
        
        public static void AddProductView(int branchSelected)
        {
            int option;
            Console.Clear();
            Console.WriteLine("\n[Tipo de producto a crear]");
            Console.WriteLine("\n1- TV.");
            Console.WriteLine("\n2- Heladera.");
            Console.WriteLine("\n3- Lavarropas.");
            Console.Write("Ingrese una opción: ");

            if (!int.TryParse(Console.ReadLine(), out option)) option = -1;

            switch (option)
            {
                case 1:
                    {
                        Console.Clear();
                        Console.WriteLine("\n[Creando TV]");
                        Console.WriteLine("\nIngrese el codigo del producto");
                        Console.Write("R:");
                        string inputCode = Console.ReadLine();
                        bool codeIsString = int.TryParse(inputCode, out int code);
                        if (!codeIsString)
                        {
                            Console.WriteLine("El codigo debe estar compuesto solamente por numeros, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        Console.Write("R: ");
                        string inputPrice = Console.ReadLine();
                        bool priceIsString = double.TryParse(inputPrice, out double price);
                        if (!priceIsString)
                        {
                            Console.WriteLine("Precio no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }

                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        string inputStock = Console.ReadLine();
                        bool stockIsString = int.TryParse(inputStock, out int stock);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Opcion no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el tamaño de la pantalla (Expresado en pulgadas, ejemplo 55.5)");
                        Console.Write("R: ");
                        string inputInches = Console.ReadLine();
                        bool inchesIsString = double.TryParse(inputInches, out double inches);
                        if (!inchesIsString)
                        {
                            Console.WriteLine("Pulgadas no validas, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el tipo de pantalla de la TV");
                        Console.Write("R: ");
                        string screenType = Console.ReadLine();
                            
                        Televisor newTv = new Televisor(code, name, (decimal)price, stock, (int)inches, screenType, branchSelected);

                        try
                        {
                            newTv.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        //if (branchSelected == 1)
                        //{
                        //    Program.productsListCentro.Add(newTv);
                        //}
                        //else if (branchSelected == 2)
                        //{
                        //    Program.productsListNorte.Add(newTv);
                        //}
                        //Console.Clear();

                        Thread.Sleep(1500);
                        break;
                    }

                case 2:
                    {
                        Console.Clear();
                        Console.WriteLine("\n[Creando Heladera]");
                        Console.WriteLine("\nIngrese el codigo del producto");
                        Console.Write("R:");
                        string inputCode = Console.ReadLine();
                        bool codeIsString = int.TryParse(inputCode, out int code);
                        if (!codeIsString)
                        {
                            Console.WriteLine("El codigo debe estar compuesto solamente por numeros, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        Console.Write("R: ");
                        string inputPrice = Console.ReadLine();
                        bool priceIsString = decimal.TryParse(inputPrice, out decimal price);
                        if (!priceIsString)
                        {
                            Console.WriteLine("Precio no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        string inputStock = Console.ReadLine();
                        bool stockIsString = int.TryParse(inputStock, out int stock);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Opcion no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese la capacidad de la heladera (Expresada en litros, ejemplo 350.5)");
                        Console.Write("R: ");
                        string inputCapacity = Console.ReadLine();
                        bool capacityIsString = int.TryParse(inputCapacity, out int capacity);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Capacidad no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el tipo de heladera (Ejemplo: sin freezer, con freezer, etc)");
                        Console.Write("R: ");
                        string type = Console.ReadLine();

                        Heladera newRefrigerator = new Heladera(code, name, price, stock, capacity, type, branchSelected);

                        try
                        {
                            newRefrigerator.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        } catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        //if (branchSelected == 1)
                        //{
                        //    Program.productsListCentro.Add(newRefrigerator);

                        //}
                        //else if (branchSelected == 2)
                        //{
                        //    Program.productsListNorte.Add(newRefrigerator);
                        //}

                        Console.Clear();


                        Console.WriteLine("\nProducto agregado correctamente.");
                        Thread.Sleep(1500);

                        break;
                    }

                case 3:
                    {
                        Console.Clear();
                        Console.WriteLine("[Creando lavarropas]");
                        Console.WriteLine("\nIngrese el codigo del producto");
                        Console.Write("R:");
                        string inputCode = Console.ReadLine();
                        bool codeIsString = int.TryParse(inputCode, out int code);
                        if (!codeIsString)
                        {
                            Console.WriteLine("El codigo debe estar compuesto solamente por numeros, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el nombre del producto");
                        Console.Write("R: ");
                        string name = Console.ReadLine();
                        Console.WriteLine("\nIngrese el precio del producto (Con dos digitos al final, ejemplo: 1000.00)");
                        Console.Write("R: ");
                        string inputPrice = Console.ReadLine();
                        bool priceIsString = decimal.TryParse(inputPrice, out decimal price);
                        if (!priceIsString)
                        {
                            Console.WriteLine("Precio no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el stock disponible en la sucursal");
                        Console.Write("R: ");
                        string inputStock = Console.ReadLine();
                        bool stockIsString = int.TryParse(inputStock, out int stock);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Opcion no valido, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese la capacidad de carga del lavarropas (Expresada en kg, ejemplo 7.5)");
                        Console.Write("R: ");
                        string inputCapacity = Console.ReadLine();
                        bool capacityIsString = int.TryParse(inputCapacity, out int loadCapacity);
                        if (!stockIsString)
                        {
                            Console.WriteLine("Opcion no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nIngrese el tipo de lavarropas (Ejemplo: carga frontal, carga superior, etc)");
                        Console.Write("R: ");
                        string type = Console.ReadLine();

                        Lavarropas newWashingMachine = new Lavarropas(code, name, price, stock, loadCapacity, type, branchSelected);

                        try
                        {
                            newWashingMachine.SaveInDatabase();
                            Console.WriteLine("\nProducto agregado a la Base de Datos correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al guardar en BD: {ex.Message}");
                        }

                        //if (branchSelected == 1)
                        //{
                        //    Program.productsListCentro.Add(newWashingMachine);

                        //}
                        //else if (branchSelected == 2)
                        //{
                        //    Program.productsListNorte.Add(newWashingMachine);
                        //}

                        Console.Clear();


                        Console.WriteLine("\nProducto agregado correctamente.");
                        Thread.Sleep(1500);

                        break;
                    }

                default:
                    {
                        Console.Clear();
                        Console.WriteLine("\nOpción no válida.");
                        Thread.Sleep(1500);

                        break;
                    }
            }
        }


    
    
    }
}
