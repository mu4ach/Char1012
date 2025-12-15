using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Char1012
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char letter = 'a';
            char digit = '2';
            char symbol = '$';

            char heart = '\u2665';
            Console.WriteLine(heart);

            char.IsLetter('H');
            char.IsDigit('3');
            char.ToLower('H');
            char.ToUpper('a');

            string name = "Айназ";
            string group = "223 СИС";
            string emptyString = " ";
            Console.WriteLine(name + emptyString + group); // конкатенация
            // Интерполяция строк
            Console.WriteLine($"Студент {name}, обучается в группе {group}");
            int len = group.Length; //7
            char firstLetter = name[0]; //A

            // поиск подстроки
            string sentence = "Кот сидит на трубе";
            int position = sentence.IndexOf("Сидит"); //4
            bool contains = sentence.Contains("на"); // true
            //проверка начала и конца строки
            bool start = sentence.StartsWith("Кот"); //начало
            bool end = sentence.EndsWith("трубе"); //конец
            //Изменение регистра
            string mixed = "ПрИвет";
            string lower = mixed.ToLower();
            Console.WriteLine(mixed.ToUpper());
            Console.WriteLine(lower);

            //удаление лишних пробелов
            string withSpaces = "   text   ";
            Console.WriteLine(withSpaces);
            Console.WriteLine(withSpaces.Trim()); // удаляет лишние пробелы
            Console.WriteLine(withSpaces.TrimStart()); //удаляет лишние пробелы в начале строки
            Console.WriteLine(withSpaces.TrimEnd()); // удаляет лишние пробелы в конце строки

            //замена слова
            string original = "Я люблю яблоки";
            string replaced = original.Replace("яблоки", "груши");
            Console.WriteLine(original);
            Console.WriteLine(replaced);
            //разделение на подстроки
            string kanzTovars = "карандаш,ручка,линейка,тетрадь";
            string[] kanzTovArray = kanzTovars.Split(',');
            /*kanxToArray будет хранить
             * [0] крандаш
             * [1] ручка
             * [2] линейка
             * [3] тетрадь
             */
            //объединение подстрок (склейка)
            string[] words = { "Привет", "223", "группа!" };
            string sentence1 = string.Join(" ", words);
            string sentence2 = string.Join(", ", words);
            Console.WriteLine(sentence1);
            Console.WriteLine(sentence2);

            StringBuilder sb = new StringBuilder();
            //быстрое добавление
            sb.Append("Привет");
            sb.Append(" ");
            sb.Append("мир!");
            //Вставка в определенную позицию
            sb.Insert(6, "Дорогой!");
            //замена
            sb.Replace("Дорогой!", " любимый");
            string finalString = sb.ToString();
            Console.WriteLine(finalString);
        }
    }
}
