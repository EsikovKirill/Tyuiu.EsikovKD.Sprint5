using System;
using System.IO;

using Tyuiu.EsikovKD.Sprint5.Task1.V16.Lib;

namespace Tyuiu.EsikovKD.Sprint5.Task1.V16
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Есиков Кирилл Дмитриевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = sin(x) + 2x/3 - cos(x) * 4x. Произвести             *");
            Console.WriteLine("* табулирование f(x) на заданном диапазоне [-5; 5] с шагом 1. Произвести  *");
            Console.WriteLine("* проверку деления на ноль. При делении на ноль вернуть значение 0.       *");
            Console.WriteLine("* Результат сохранить в текстовый файл OutPutFileTask1.txt и вывести на   *");
            Console.WriteLine("* консоль в таблицу. Значения округлить до двух знаков после запятой.     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int start = -5;
            int stop = 5;
            Console.WriteLine("Диапазон: [" + start + "; " + stop + "], шаг 1");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(start, stop);
            string[] lines = File.ReadAllLines(path);
            Console.WriteLine("x\ty");
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine((start + i) + "\t" + lines[i]);
            }
            Console.WriteLine("Файл: " + path);

            Console.ReadKey();
        }
    }
}
