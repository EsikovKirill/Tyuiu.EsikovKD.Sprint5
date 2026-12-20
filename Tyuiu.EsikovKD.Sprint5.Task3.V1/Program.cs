using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task3.V1.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task3.V1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Есиков Кирилл Дмитриевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение y(x) = (x^3 - 8) / (2x^2). Вычислить его значение при x  *");
            Console.WriteLine("* = 3, результат сохранить в бинарный файл OutPutFileTask3.bin и вывести  *");
            Console.WriteLine("* на консоль. Округлить до трех знаков после запятой.                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 3;
            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(x);
            double y;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                y = reader.ReadDouble();
            }
            Console.WriteLine("y = " + y);
            Console.WriteLine("Файл: " + path);

            Console.ReadKey();
        }
    }
}
