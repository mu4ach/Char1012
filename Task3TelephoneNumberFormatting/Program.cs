using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3TelephoneNumberFormatting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string phone = "+79161234567";
            Console.WriteLine($"Исходный номер: {phone}");
            Console.WriteLine($"Форматированный номер: {phone.Substring(0,2)} ({phone.Substring(2,3)}) " +
                $"{phone.Substring(5,3)}-{phone.Substring(8,2)}-{phone.Substring(10,2)}");
        }
    }
}
