using System;
using System.Collections.Generic;
using System.Text;

namespace Sultanov.Lab
{
    internal class Lab4
    {
        public static void Main(string[] args)
        {

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("Выберите действие:\n1. Отгадай ответ\n2. Об авторе\n" +
                    "3. Сортировка массива\n4. Выход.");
                int choose = Met.Choosing();
                switch (choose)
                {
                    case 1:
                        Met.Otgaday();
                        break;
                    case 2:
                        Met.Name();
                        break;
                    case 3:
                        Met.N3();
                        break;
                    case 4:
                        exit = Met.Leave();
                        break;
                    default:
                        Console.WriteLine("Нет такого варианта");
                        break;
                }
            }
            Console.WriteLine("Программа завершена. Для выхода нажмите на любую клавишу");
        }
    }
}
