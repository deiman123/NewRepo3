using System;

namespace ArrayCompress
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   СЖАТИЕ МАССИВА (удаление каждого второго)");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Random rnd = new Random();

            try
            {
                Console.Write("Введите количество элементов n: ");
                int n = int.Parse(Console.ReadLine());

                if (n <= 0)
                {
                    Console.WriteLine("Ошибка: n должно быть больше 0!");
                    return;
                }

                // Создание и заполнение массива случайными числами
                int[] arr = new int[n];
                Console.WriteLine("\nСгенерированный массив:");

                for (int i = 0; i < n; i++)
                {
                    arr[i] = rnd.Next(1, 100);
                    Console.Write($"{arr[i]} ");
                }
                Console.WriteLine();

                // Сжатие
                int newSize = 0;
                for (int i = 0; i < n; i++)
                {
                    if (i % 2 == 0)
                    {
                        arr[newSize] = arr[i];
                        newSize++;
                    }
                }

                // Вывод результата
                Console.WriteLine("\nПосле сжатия (удалены каждый второй элемент):");
                for (int i = 0; i < newSize; i++)
                {
                    Console.Write($"{arr[i]} ");
                }

                Console.WriteLine($"\n\nИсходный размер: {n}, новый размер: {newSize}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите целое число!");
            }

            Console.WriteLine("\n\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}