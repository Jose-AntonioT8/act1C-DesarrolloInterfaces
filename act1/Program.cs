using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Introduce el tamaño del array: ");
            int size = int.Parse(Console.ReadLine());
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine("Introduce el valor para la posición " + i + ": ");
                array[i] = int.Parse(Console.ReadLine());
            }
            int suma = 0;
            for (int i = 0; i < size; i++)
            {
                suma += array[i];
            }
            double media = (double)suma / size;
            Console.WriteLine("La media es: " + media);
            Console.WriteLine("La suma es: " + suma);
        }
    }
}
