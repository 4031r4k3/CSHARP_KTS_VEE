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
            //Console.Write("Введите резмер массива: ");
            //int size = int.Parse(Console.ReadLine());
            //int[] numbers = new int[size];

            //Console.WriteLine("Введите числа в этот массив:");
            //for (int i = 0; i < size; i++)
            //{
            //    int number = int.Parse(Console.ReadLine());
            //    numbers[i] = number;
            //}
            //Console.Write("Элементы вашего массива:");
            //foreach (int i in numbers) { Console.Write(i + " "); }



            Console.WriteLine("Введите длину вашего нового массива");
            int l = int.Parse(Console.ReadLine());
            int lenght = l + 1;
            int[] array = new int[lenght];
            Console.Write("В вашем массиве находятся цифры ");
            for (int i = 0; i <= l; i++)
            {
                array[i] = i;
                Console.Write(array[i] + " ");
            }
        }
    }
}
// int[6] array = { 0, 1, 2, 3, 4, 5 };