using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TP1_Programacion3.Classes;

namespace TP1_Programacion3.Views
{
    internal class Sale_Product
    {
        public static void SaleView(int branchOption)
        {
            if (branchOption == 1)
            {
                Console.Clear();
                Console.WriteLine("Ingrese el id del producto a vender");
                Console.Write("R: ");
                string input = Console.ReadLine();
                bool isString = int.TryParse(input, out int productId);
                bool productFound = false;

                foreach (Product product in Program.productsListCentro)
                {
                    if (productId == product.GetId())
                    {
                        productFound = true;
                        Console.WriteLine("\nProducto encontrado!");
                        Console.WriteLine("\nIngrese la cantidad a vender");
                        Console.Write("R: ");
                        string inputQuantity = Console.ReadLine();
                        bool amountIsString = int.TryParse(inputQuantity, out int quantity);
                        if (!amountIsString)
                        {
                            Console.WriteLine("Opcion no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        if (quantity > product.GetStock())
                        {
                            Console.WriteLine("\nLa cantidad a vender supera el stock existente.");
                            Thread.Sleep(1500);
                            break;
                        }
                        if (quantity < 0)
                        {
                            Console.WriteLine("\nLa cantidad a vender no debe ser un numero negativo.");
                            Thread.Sleep(1500);
                            break;
                        }
                        if (quantity == 0)
                        {
                            Console.WriteLine("\nLa cantidad a vender no debe ser 0.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nElija el metodo de pago");
                        Console.WriteLine("\n1- Efectivo.");
                        Console.WriteLine("\n2- 6 cuotas sin interes.");
                        Console.WriteLine("\n3- 12 cuotas con interes.");
                        Console.Write("R: ");
                        string inputPayment = Console.ReadLine();
                        bool paymentOptionIsString = int.TryParse(inputPayment, out int paymentOption);
                        if (!paymentOptionIsString || paymentOption < 0 || paymentOption > 3)
                        {
                            Console.WriteLine("Opcion no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                        }
                        else
                        {
                            product.Sale(quantity, paymentOption);
                        }
                        Console.Clear();
                        break;
                    }
                }
                if (!isString || !productFound)
                {
                    Console.WriteLine("Producto no encontrado, volviendo al menu anterior...");
                    Thread.Sleep(1500);
                }
            }
            if(branchOption == 2)
            {
                Console.Clear();
                Console.WriteLine("Ingrese el id del producto a vender");
                Console.Write("R: ");
                string input = Console.ReadLine();
                bool isString = int.TryParse(input, out int productId);
                bool productFound = false;

                foreach (Product product in Program.productsListNorte)
                {
                    if (productId == product.GetId())
                    {
                        productFound = true;
                        Console.WriteLine("\nProducto encontrado!");
                        Console.WriteLine("\nIngrese la cantidad a vender");
                        Console.Write("R: ");
                        string inputQuantity = Console.ReadLine();
                        bool amountIsString = int.TryParse(inputQuantity, out int quantity);
                        if (!amountIsString)
                        {
                            Console.WriteLine("Opcion no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                            break;
                        }
                        if (quantity > product.GetStock())
                        {
                            Console.WriteLine("\nLa cantidad a vender supera el stock existente.");
                            Thread.Sleep(1500);
                            break;
                        }
                        if (quantity < 0)
                        {
                            Console.WriteLine("\nLa cantidad a vender no debe ser un numero negativo.");
                            Thread.Sleep(1500);
                            break;
                        }
                        if (quantity == 0)
                        {
                            Console.WriteLine("\nLa cantidad a vender no debe ser 0.");
                            Thread.Sleep(1500);
                            break;
                        }
                        Console.WriteLine("\nElija el metodo de pago");
                        Console.WriteLine("\n1- Efectivo.");
                        Console.WriteLine("\n2- 6 cuotas sin interes.");
                        Console.WriteLine("\n3- 12 cuotas con interes.");
                        Console.Write("R: ");
                        string inputPayment = Console.ReadLine();
                        bool paymentOptionIsString = int.TryParse(inputPayment, out int paymentOption);
                        if (!paymentOptionIsString || paymentOption < 0 || paymentOption > 3)
                        {
                            Console.WriteLine("Opcion no valida, volviendo al menu.");
                            Thread.Sleep(1500);
                        }
                        else
                        {
                            product.Sale(quantity, paymentOption);
                        }
                        Console.Clear();
                        break;
                    }
                }
                if (!isString || !productFound)
                {
                    Console.WriteLine("Producto no encontrado, volviendo al menu anterior...");
                    Thread.Sleep(1500);
                }
            }
        }
    }
}
