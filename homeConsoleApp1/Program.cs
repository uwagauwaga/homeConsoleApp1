using System;

namespace homeConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Простой конвертер валют. Без возможности выбора валюты. Тип валют на выбор.

            string str;

            double a, b;

            Console.WriteLine("КОНВЕРТЕР ВАЛЮТ С BYN В $");

            Console.WriteLine("Введите ваше значение BYN");

            str = Console.ReadLine();

            a = Convert.ToDouble(str);

            b = a * 3.33;

            Console.WriteLine("Согласно курса:");

            Console.WriteLine(a + " BYN");

            Console.WriteLine(b + "$");









                                          // Введите 3 числа и выведите на экран значение суммы и произведения этих чисел

            /*string str;

            int a, b, c, d, f;

            Console.WriteLine("Для получения суммы и произведения введите число 1");

            str = Console.ReadLine();

            a = Convert.ToInt32(str);

            Console.WriteLine("Введите число 2");

            str = Console.ReadLine();

            b = Convert.ToInt32(str);

            Console.WriteLine("Введите число 3");

            str = Console.ReadLine();

            c = Convert.ToInt32(str);

            d = a + b + c;

            f = a * b * c;

            Console.WriteLine("Сумма чисел = " + d + " Произведение чисел = " + f);

                                                 /* Среднее арифметическое 2х чисел
             
            string str; 
            
            int a, b;

            double c;
            
            Console.WriteLine("Введите число 1");
            
            str = Console.ReadLine();
            
            a = Convert.ToInt32(str);
            
            Console.WriteLine("Введите число 2");
            
            str = Console.ReadLine();
            
            b = Convert.ToInt32(str);

            c = (a + b) / 2;

            Console.WriteLine("Среднее арифметическое = " + c);
            */

        }
    }
}
