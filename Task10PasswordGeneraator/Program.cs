using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task10PasswordGeneraator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string lowercasealphabet = "abcdefghijklmnopqrstuvwxyz";
            string uppercasealphabet = lowercasealphabet.ToUpper();
            string numbersalphabet = "0123456789";
            int Generator = 0;
            int lowercasealphabetcount = 3;
            int uppercasealphabetcount = 2;
            int numbersalphabetcount = 3;
            Random RND = new Random();
            StringBuilder sb = new StringBuilder();
            while (sb.Length < 8)
            {
                Generator = RND.Next(0, 3);
                if (Generator == 0 && lowercasealphabetcount != 0)
                {
                    int index = RND.Next(0, lowercasealphabet.Length);
                    sb.Append(lowercasealphabet[index]);
                    lowercasealphabetcount--;
                }
                else if (Generator == 1 && uppercasealphabetcount != 0)
                {
                    int index = RND.Next(0, uppercasealphabet.Length);
                    sb.Append(uppercasealphabet[index]);
                    uppercasealphabetcount--;
                    }
                else if (Generator == 2 && numbersalphabetcount != 0)
                {
                    int index = RND.Next(0, numbersalphabet.Length);
                    sb.Append(numbersalphabet[index]);
                    numbersalphabetcount--;
                }
            }
            Console.WriteLine($"\t===Ваш супер сложный пароль: {sb}");
        }
    }
}
