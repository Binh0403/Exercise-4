using System.ComponentModel.Design;
using System.Drawing;
using System.Linq.Expressions;

namespace Exercise_4
{
    internal class B4
    {
        static void Main()
        {
            Ex01();
            Ex02();
            Ex03();
            Ex04();
            Ex05();
            Ex09();
        }
        /// <summary>
        /// Write a C# Sharp program to check whether a given number is even or odd.
        /// </summary>
        static void Ex01()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Mời nhập vào số nguyên");
            int x = int.Parse(Console.ReadLine());
            if (x % 2 == 0)
            {
                Console.WriteLine($"Số {x} là số chẵn");
            }
            else
            {
                Console.WriteLine($"Số {x} là số lẻ");
            }
        }
        /// <summary>
        /// Write a C# Sharp program to find the largest of three numbers.
        /// </summary>
        static void Ex02()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Enter a first number");
            double x = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter a second number");
            double y = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter a third number");
            double z = double.Parse(Console.ReadLine());
            int max;
            max = (int)x;
            switch (x < y)
            {
                case true:
                    max = (int)y;
                    break;
            }
            switch (x < z)
            {
                case true:
                    max = (int)z;
                    break;
            }
            Console.WriteLine($"Số lớn nhất trong ba số là {max}");

        }
        /// <summary>
        /// Write a C# Sharp program to accept a coordinate point in an X coordinate system and determine in which quadrant the coordinate point lies
        /// </summary>
        static void Ex03()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Nhập vào x");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập vào y");
            int y = int.Parse(Console.ReadLine());
            if (x > 0 && y > 0)
            {
                Console.WriteLine("Nằm ở góc phần tư 1 ");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine("Nằm ở góc phần tư 2 ");
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine("Nằm ở góc phần tư 3 ");
            }
            else if (x < 0 && y < 0)
            {
                Console.WriteLine("Nằm ở góc phần tư 4 ");
            }
            else if (x == 0 && y == 0)
            {
                Console.WriteLine("Nằm ở trục tọa độ ");
            }
            else if (x == 0 && y != 0)
            {
                Console.WriteLine("Nằm ở trục y ");
            }
            else
            {
                Console.WriteLine("Nằm ở trục x ");
            }
        }
        /// <summary>
        /// Write a program to check whether a triangle is Equilateral, Isosceles or Scalenes
        /// </summary>
        static void Ex04()
        {
            Console.OutputEncoding= System.Text.Encoding.UTF8;
            Console.WriteLine("Mời nhập góc x");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập góc y");
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập góc z");
            int z = int.Parse(Console.ReadLine());
            switch (x == y && y == z && x==z)
            {
                case true:
                    Console.WriteLine("Đây là tam giác đều");
                    break;
            }
            switch ( x == y || y == z || z==x) 
            {
                case true:
                    Console.WriteLine("Day la tam giac can");
                    break;
                default:
                    Console.WriteLine(" day la tam giac thuong");
                    break;
            }
        }
        /// <summary>
        /// Write a program to read 10 numbers and find their average and sum
        /// </summary>
        static void Ex05()
        {
            double sum =0;
            double avr = 0;
            for (int i = 0; i < 11; i++)
            {
                Console.WriteLine($"Enter 10 numbers, number {i} là");
                double x = Convert.ToDouble(Console.ReadLine());
                sum += x;
            }
            avr = sum / 10;
            Console.WriteLine($"sum = {sum}");
            Console.WriteLine($"avr = {avr}");
        }
        static void Ex09()
        {
            Console.WriteLine("\n Chào mừng đến game guess number\n");
            Console.Write("Mời chọn level [ 1 - Hard (4times), 2 - Normal [7times], 3 - Easy [10times]");
            int level = int.Parse(Console.ReadLine());
            int times = 10;
            times = level == 1 ? 4 : 7;
            Random rnd = new Random();
            int bot=rnd.Next(0,100)+1;
            bool victory = false;
            for (int i = 0; i < times; i++)
            {
                Console.WriteLine($"{i + 1}. Guess the number [1-100]");
                int man = int.Parse(Console.ReadLine());

                if (man == bot)
                {
                    victory = true;
                    Console.WriteLine("You are Genius");
                    break;
                }
                else
                {
                    if (man > bot)
                    {
                        Console.WriteLine("Lower digit");
                    }
                    else
                    {
                        Console.WriteLine("Higher digit");
                    }
                }
                if (!victory)
                {
                    Console.WriteLine($"Bot think {bot}, You are wrong");
                }
                Console.Write("\n Wanna play again, y or n");
                string anw = Console.ReadLine();
                if (anw.ToLower().Equals("N")) ;
                {
                    Console.WriteLine("Bye, See ya");
                    break;
                }
            }
                while (true);
        }
    }
}