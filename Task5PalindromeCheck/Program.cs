using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5PalindromeCheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Проверка на палиндром===");
            Console.WriteLine("Введите слово для проверки на палиндромность");
            string word = Console.ReadLine();
            word = word.Trim().ToLower();
            int okay = Convert.ToInt32(word.Length / 2);
            string firsthalf = word.Substring(0, okay);
            string secondhalf = "";
            string secondHalfRaw;
            if (word.Length % 2 == 0)
                secondHalfRaw = word.Substring(okay, okay);
            else
                secondHalfRaw = word.Substring(okay + 1, okay);
            StringBuilder sb = new StringBuilder();
            for (int i = secondHalfRaw.Length - 1; i >= 0; i--)
            {
                sb.Append(secondHalfRaw[i]);
            }
            string secondHalfReversed = sb.ToString();
            if (firsthalf == secondHalfReversed)
            {
                Console.WriteLine("Слово палиндром");
            }
            else
            {
                Console.WriteLine("Слово НЕ палиндром");
            }
        }
    }
}
