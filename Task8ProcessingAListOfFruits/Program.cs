using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8ProcessingAListOfFruits
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fruits = "яблоко, банан, апельсин, киви, груша";
            Console.WriteLine("fruits = \"яблоко, банан, апельсин, киви, груша\"");
            fruits = fruits.Trim();
            var fruitsarray = fruits.Split(',');
            var sortedfruits = fruitsarray.OrderBy(f => f);
            StringBuilder sb = new StringBuilder();
            foreach (var fruit in sortedfruits)
            {
                sb.Append($"{fruit.Trim()}; ");
            }
            sb[0] = char.ToUpper(sb[0]);
            sb.Length = sb.Length - 2;
            sb.Append(".");
            Console.WriteLine(sb);
        }
    }
}
