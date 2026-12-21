using System;
using System.Dynamic;

namespace Lesson_1
{
    class Program
    {
        public static void Main()
        {
            Console.Write("Create name: ");
            string name = Convert.ToString(Console.ReadLine());
            Console.Write("Create city: ");
            string city = Convert.ToString(Console.ReadLine());
            Console.Write("Create age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Your info: \nName: {name} \nCity: {city} \nAge: {age}");
        }

        public static void Test()
        {
            for (int i = 1; i < 5; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        public static void test1()
        {
            Console.WriteLine("Salom");
        }
    }
}