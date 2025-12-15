using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4EmailMasking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string email = "user.example@gmail.com";
            Console.WriteLine($"Исходная почта: {email}");
            Console.WriteLine($"Почта содержит знак \"@\": {email.Contains("@")}");
            int atIndex = email.IndexOf("@");
            string userName = "";
            for (int i = 0; i < atIndex; i++)
            {
                userName += email[i];
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < userName.Length; i++)
            {
                sb.Append("*");
            }
            for (int i = atIndex; i < email.Length; i++)
            {
                sb.Append(email[i]);
            }
            Console.WriteLine(sb);
        }
    }
}
