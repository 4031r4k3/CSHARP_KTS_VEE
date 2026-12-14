using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArraysKTCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите резмер массива: ");
            int size = int.Parse(Console.ReadLine());
            int[] numbers = new int[size];

            Console.WriteLine("Введите числа в этот массив:");
            for (int i = 0; i < size; i++)
            {
                int number = int.Parse(Console.ReadLine());
                numbers[i] = number;
            }
            Console.Write("Элементы вашего массива:");
            foreach (int i in numbers)
            { Console.Write(i + " "); }
        }
    }
}
