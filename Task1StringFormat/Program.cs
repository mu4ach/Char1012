using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1StringFormat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Форматирование Строки===");
            Console.WriteLine();
            Console.WriteLine("Введите ваше [Имя]");
            string name = Console.ReadLine();
            Console.WriteLine("===");
            name = name.Trim().ToLower();
            string formattedname = char.ToUpper(name[0]) + name.Substring(1);
            Console.WriteLine(formattedname);
            Console.WriteLine();
            Console.WriteLine("Введите ваш [ГОРОД]");
            string city = Console.ReadLine();
            Console.WriteLine("===");
            city = city.Trim().ToUpper();
            Console.WriteLine(city);
        }
    }
}
