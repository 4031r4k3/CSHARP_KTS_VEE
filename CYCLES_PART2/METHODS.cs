using CYCLES_PART2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CYCLES_PART2
{
    internal class METHODS
    {
        public static int RandomNumberGenerator()
        {
            int a = 1;
            int b = 10;
            Random r = new Random();
            int secretNumber = r.Next(a, b);
            return secretNumber;
        }

        public static int Guess(int SecretNumber)
        {
            int guess = int.Parse(Console.ReadLine());
            if (guess == SecretNumber)
            {
                return guess;
            }
            else
            {
                return guess;
            }
        }
        public static int Numberss()
        {
            Console.WriteLine("GIMME YOUR  NUMBERRR!!");
            int c = int.Parse(Console.ReadLine());
            return c;
        }

        public static void rectangle()
        {
            Console.WriteLine("Результат:");
            int height = 10;
            int width = 20;
            for (int i = 1; i <= height; i++)
            {

                if (i == 1 || i == height)
                {
                    Console.WriteLine(new string('-', width));
                }
                else
                {
                    string line = new string('0', width);
                    char wall = '|';
                    string fill = line.Substring(1, width - 2);
                    Console.WriteLine(wall + fill + wall);
                }
            }
        }
        public static void tree(int el)
        {
            // i - счетчик строк
            // j - цифра выводящаяся в консоль
            // k - счетчик чисел в строке
            int j = 1;
            int k = 1;
            for (int i = 1; j < el; i++)
            {
                do
                {
                    if (j >= el) break;
                    Console.Write($"{j} ");
                    j++;
                    k++;
                }
                while (k < i);
                k = 0;
                Console.WriteLine();
            }
            Console.WriteLine(el);
        }
    }
}
