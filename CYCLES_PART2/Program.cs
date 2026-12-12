using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CYCLES_PART2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int secretNumber = METHODS.RandomNumberGenerator();
            Console.WriteLine("Угадай случайное число!");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"(it's {secretNumber})");
            Console.ResetColor();
            for (int tries = 5; tries >= 0; tries--)
            {
                int guessed = METHODS.Guess(secretNumber);
                if (guessed == secretNumber)
                {
                    Console.WriteLine("УРААА У ТЕБЯ ПОЛУЧИЛОСЬ!!");
                    break;
                }
                else if (tries == 0)
                {
                    Console.WriteLine("Попытки закончились :(");
                }
                else if (guessed > secretNumber)
                {
                    Console.WriteLine("Оно меньше!");

                }
                else if (guessed < secretNumber)
                {
                    Console.WriteLine("Оно больше!");
                }
            }
            Console.WriteLine("Введите диапазон чисел:");

            int i = int.Parse(Console.ReadLine());
            int j = int.Parse(Console.ReadLine());

            int start = Math.Min(i, j);
            int end = Math.Max(i, j);

            for (int g = start; g <= end; g++)
            {
                int current = g;
                Console.WriteLine($"Число {g}:");
                while (current >= 1)
                {
                    if (current == 1)
                    {
                        Console.WriteLine("результат 1.");
                        break;
                    }
                    else if (current % 2 != 0)
                    {

                        current = (current * 3 + 1) / 2;
                        Console.WriteLine($"В процессе... {current}");
                    }
                    else
                    {
                        current /= 2;
                        Console.WriteLine($"В процессе... {current}");
                    }
                }
            }
            Console.WriteLine("Проверка диапазона завершена.");

            for (int a = 1; a <= 10000; a++)
            {
                int b = 0;
                for (int c = 1; c <= a / 2; c++)
                {
                    if (a % c == 0)
                    {
                        b += c;
                    }
                }
                if (b == a && a != 0)
                {
                    Console.WriteLine("Число " + a + " совершенное.");
                }
            }
            METHODS.rectangle();
            int el = int.Parse(Console.ReadLine());
            Console.WriteLine("Результат:");
            METHODS.tree(el);
        }
    }
}