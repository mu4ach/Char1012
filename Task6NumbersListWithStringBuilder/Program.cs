using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6NumbersListWithStringBuilder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 1; i <= 10 ; i++)
            {
                sb.Append(i);
                sb.Append(",");
                sb.Append(" ");
            }
            sb.Length = sb.Length - 2;
            sb.Append(".");
            sb.Insert(0, "Числа: ");
            Console.WriteLine(sb);
        }
    }
}
