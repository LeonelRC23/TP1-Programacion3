using System;
using System.Collections.Generic;
using System.Threading;
using TP1_Programacion3.Classes;
using TP1_Programacion3.Views;
using TP1_Programacion3.Conections;

namespace TP1_Programacion3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int branchOption;
            int productsOption;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE VENTAS ===");
                Console.WriteLine("1- Sucursal centro.");
                Console.WriteLine("2- Sucursal norte.");
                Console.WriteLine("0- Salir.");
                Console.Write("Seleccione una sucursal: ");


                if (!int.TryParse(Console.ReadLine(), out branchOption))
                {
                    branchOption = -1;
                    Console.Clear();
                    Console.WriteLine("Entrada no valida, presione una tecla para continuar...");

                    Console.ReadKey();

                    Console.Clear();

                    continue;
                }

                {
                    if (branchOption == 1 || branchOption == 2)
                    {
                        Console.Clear();
                        Console.WriteLine("\nSucursal seleccionada correctamente");
                        Thread.Sleep(1100);
                        Console.Clear();
                    }

                }
                if (branchOption == 1)
                {
                    do
                    {
                        Console.Clear();
                        Console.WriteLine("\n--- Menú de Sucursal Centro ---");
                        Console.WriteLine("1- Agregar un producto.");
                        Console.WriteLine("2- Listar productos.");
                        Console.WriteLine("3- Vender un producto.");
                        Console.WriteLine("4- Editar un producto.");
                        Console.WriteLine("5- Eliminar un producto.");
                        Console.WriteLine("0- Volver al menú de sucursales.");
                        Console.Write("Ingrese una opción: ");

                        if (!int.TryParse(Console.ReadLine(), out productsOption)) productsOption = -1;

                        switch (productsOption)
                        {
                            case 1:
                                Add_Product.AddProductView(1);
                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("\n[Listado de Productos]");
                                Sucursal newSucursal = new Sucursal(1);
                                newSucursal.showProducts();
                                Console.ReadKey();
                                break;
                            case 3:
                                Sale_Product.SaleView(branchOption);
                                break;
                            case 4:
                                Edit_Product.EditProductView(1);
                                break;
                            case 5:
                                Delete_Product.DeleteProductView(1);
                                break;
                            case 0:
                                Console.Clear();
                                Console.WriteLine("\nVolviendo al menú principal...");
                                Thread.Sleep(1100);
                                Console.Clear();
                                break;
                            default:
                                Console.Clear();
                                Console.WriteLine("\nOpción no válida.");
                                Thread.Sleep(1500);
                                break;
                        }

                    } while (productsOption != 0);
                }
                else if (branchOption == 2)
                {
                    do
                    {
                        Console.Clear();
                        Console.WriteLine("\n--- Menú de Sucursal Norte ---");
                        Console.WriteLine("1- Agregar un producto.");
                        Console.WriteLine("2- Listar productos.");
                        Console.WriteLine("3- Vender un producto.");
                        Console.WriteLine("4- Editar un producto.");
                        Console.WriteLine("5- Eliminar un producto.");
                        Console.WriteLine("0- Volver al menú de sucursales.");
                        Console.Write("Ingrese una opción: ");
                        if (!int.TryParse(Console.ReadLine(), out productsOption)) productsOption = -1;
                        switch (productsOption)
                        {
                            case 1:
                                Add_Product.AddProductView(2);
                                break;
                            case 2:
                                Console.WriteLine("\n[Listado de Productos]");
                                Sucursal newSucursal = new Sucursal(2);
                                newSucursal.showProducts();
                                Console.ReadKey();
                                break;
                            case 3:
                                Sale_Product.SaleView(branchOption);
                                break;
                            case 4:
                                Edit_Product.EditProductView(2);
                                break;
                            case 5:
                                Delete_Product.DeleteProductView(2);
                                break;
                            case 0:
                                Console.WriteLine("\nVolviendo al menú principal...");
                                break;
                            default:
                                Console.WriteLine("\nOpción no válida.");
                                break;
                        }
                    } while (productsOption != 0);
                }
                else if (branchOption != 0)
                {
                    Console.Clear();
                    Console.WriteLine("\nSucursal no encontrada.");
                    Thread.Sleep(1500);
                    Console.Clear();
                }

            } while (branchOption != 0);

            Console.WriteLine("\n¡Gracias por utilizar el sistema!");
        }

    }
}