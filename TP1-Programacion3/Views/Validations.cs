using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TP1_Programacion3.Views
{
    public class Validations
    {
        static public int ReadInt(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                Console.Write("R: ");
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("El codigo debe estar compuesto solamente por numeros,volviendo a intentar...");
                Thread.Sleep(1500);
               
            }
        }
        //Heladera(code, name, price, stock, capacity, type
        static public string ReadString(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                Console.Write("R: ");
                string value = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(value))
                    return value;
                Console.WriteLine("El valor no puede estar vacío, volviendo a intentar...");
                Thread.Sleep(1500);
                
            }


        }
        static public decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                Console.Write("R: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;
                Console.WriteLine("Debe ser un número decimal (ej: 1000.00).");
                Thread.Sleep(1500);
            }
        }
    }
}