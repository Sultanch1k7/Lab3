using System;
using System.Reflection;
using System.Diagnostics;
namespace Sultanov.Lab
{
    public class Met
    {
        public static int CheckInt()
        {
            int numgood;
            while (!int.TryParse(Console.ReadLine(), out numgood) || numgood <= 0)
            {
                Console.WriteLine("Некоректный ввод. Введите число больше 0:");
            }
            return numgood;
        }

        public static void Name()
        {
            Console.WriteLine("Султанов Тамирлан Маратович 6106-090301D");
        }

        public static int Choosing()
        {
            int choose;
            bool parse = int.TryParse(Console.ReadLine(), out choose);

            while (!parse || choose < 1 || choose > 4)
            {
                if (!parse)
                    Console.WriteLine("Введите число");
                else
                    Console.WriteLine("Введите число от 1 до 4");

                parse = int.TryParse(Console.ReadLine(), out choose);
            }
            return choose;
        }

        public static int[] CopyA(int[] original)
        {
            int[] copy = new int[original.Length];
            for (int j = 0; j < original.Length; j++)
            {
                copy[j] = original[j];
            }
            return copy;
        }
        public static int[] BubbleSort(int[] arr)
        {
            for (int g = 0; g < arr.Length - 1; g++)
            {
                for (int d = 0; d < arr.Length - 1 - g; d++)
                {
                    if (arr[d] > arr[d + 1])
                    {
                        int temp = arr[d];
                        arr[d] = arr[d + 1];
                        arr[d + 1] = temp;
                    }
                }
            }
            return arr;
        }

        public static int[] InsertionSort(int[] arr)
        {
            for (int g = 1; g < arr.Length; g++)
            {
                int save = arr[g];
                int k = g - 1;
                while (k >= 0 && arr[k] > save)
                {
                    arr[k + 1] = arr[k];
                    k--;
                }
                arr[k + 1] = save;
            }
            return arr;
        }

        public static void printAr(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }
            Console.Write("Массив: ");
            foreach (int p in arr)
            {
                Console.Write(p + " ");
            }
            Console.WriteLine();
        }

        public static void N3()
        {
            int n;
            Console.WriteLine("Введите размер массива: ");
            n = CheckInt();
            int[] arr = new int[n];
            Random rnd = new Random();
            for (int f = 0; f < arr.Length; f++)
            {
                arr[f] = rnd.Next(-25, 25);
            }
            int[] Bubble = CopyA(arr);
            int[] Insertion = CopyA(arr);

            Stopwatch sw = Stopwatch.StartNew();
            BubbleSort(Bubble);
            sw.Stop();
            double BubbleMs = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            InsertionSort(Insertion);
            sw.Stop();
            double InsertionMs = sw.Elapsed.TotalMilliseconds;

            printAr(arr);
            Console.WriteLine("Сортировка Пузырьком: ");
            printAr(Bubble);
            Console.WriteLine("Сортировка Вставками: ");
            printAr(Insertion);

            if (BubbleMs > InsertionMs)
            {
                Console.WriteLine($"Сортировка вставками быстрее сортировки пузырьком на {BubbleMs - InsertionMs:F3} мс");
            }
            else if (BubbleMs < InsertionMs)
            {
                Console.WriteLine($"Сортировка пузырьком быстрее сортировки вставками на {InsertionMs - BubbleMs:F3} мс");
            }
            else
            {
                Console.WriteLine("Время сортировок одинаковое");
            }
        }

        public static bool Leave()
        {
            bool leave = true;
            while (leave)
            {
                Console.WriteLine("Вы хотите выйти из программы? (д/н)");
                string ans = Console.ReadLine();
                if (ans == "д")
                {
                    return true;
                }
                else if (ans == "н")
                {
                    leave = false;
                }
                else
                    Console.WriteLine("Введите д или н");
            }
            return false;
        }

        public static double Game()
        {
            double a = 0;
            bool ag = true;
            while (ag)
            {
                Console.WriteLine("Введите a:");
                bool ach = double.TryParse(Console.ReadLine(), out a);
                if (ach)
                {
                    if ((Math.Sin(a) + 1) != 0)
                        ag = false;
                    else
                        Console.WriteLine("Ошибка, деление на 0");
                }
                else
                    Console.WriteLine("Введите число");
            }
            double b = 0;
            bool bg = true;
            while (bg)
            {
                Console.WriteLine("Введите b:");
                bool bch = double.TryParse(Console.ReadLine(), out b);
                if (bch)
                {
                    if (b > 0)
                        bg = false;
                    else
                        Console.WriteLine("Ошибка, введите b большее 0");
                }
                else
                    Console.WriteLine("Введите число");
            }
            double res = Math.Round(Math.PI * ((Math.Log(Math.Pow(b, 5))) / ((Math.Sin(a) + 1))), 2);
            return res;
        }

        public static void Otgaday()
        {
            double res = Game();
            Console.WriteLine("Угадайте ответ");
            int att = 3;
            bool win = false;
            while (att > 0 && !win)
            {
                double answer = 0;
                bool user = double.TryParse(Console.ReadLine(), out answer);
                if (!user)
                {
                    Console.WriteLine("Введите число");
                }
                else
                {
                    if (answer == res)
                    {
                        Console.WriteLine("Поздравляю, вы выиграли!");
                        win = true;
                    }
                    else
                    {
                        att--;
                        Console.WriteLine($"Неверно, у вас осталось {att} попыток");
                    }
                }
            }
            if (!win)
            {
                Console.WriteLine($"Вы проиграли\nПравильный ответ: {res}");
            }
        }

    }
}