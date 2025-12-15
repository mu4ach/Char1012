using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2TextAnalysis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Анализ текста===");
            Console.WriteLine();
            Console.WriteLine("text = \"C# это современный язык программирования.\"");
            Console.WriteLine();
            string text = "C# это современный язык программирования.";
            int textsymbols = Convert.ToInt32(text.Length);
            Console.WriteLine($"Количество символов в строке: {textsymbols}");
            Console.WriteLine();
            string[] textwords = text.Split(' ');
            int wordsnumber = Convert.ToInt32(textwords.Length);
            Console.WriteLine($"Количество слов в строке: {wordsnumber}");
            Console.WriteLine();
            Console.WriteLine($"Индекс слова \"язык\": {text.IndexOf("язык")}");
            Console.WriteLine();
            bool startswithcsharp = text.StartsWith("C#");
            Console.WriteLine($"Текст начинается с \"C#\": {startswithcsharp}");


        }
    }
}
