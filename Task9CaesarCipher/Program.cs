using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task9CaesarCipher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                string alphabet = "abcdefghijklmnopqrstuvwxyz";

                Console.WriteLine("Введите слово на английском (строчные буквы):");
                string input = Console.ReadLine();
                if (input == "exit")
                {
                    Console.WriteLine("Программа завершена.");
                    break;
                }
                input = input.ToLower();

                StringBuilder sb = new StringBuilder();
                int shift = 3;

                for (int i = 0; i < input.Length; i++)
                {
                    char currentLetter = input[i];
                    int currentIndex = alphabet.IndexOf(currentLetter);
                    if (currentIndex != -1)
                    {
                        int newIndex = currentIndex + shift;
                        if (newIndex >= alphabet.Length)
                        {
                            newIndex = newIndex - alphabet.Length;
                        }
                        sb.Append(alphabet[newIndex]);
                    }
                    else
                    {
                        sb.Append(currentLetter);
                    }
                }
                Console.WriteLine($"Зашифрованное слово: {sb}");

            }
        }
    }
}
