using System;
using System.Collections.Generic;
using System.Globalization;

namespace Lab3
{
    public static class Program
    {
        private const string IntegerError = "Неверное значение. Введите целое число:";

        public static void Main()
        {
            Console.WriteLine("Последовательный поиск элемента в массиве");
            Console.WriteLine();

            int n = ReadInt(
                $"Введите количество элементов n (от {Search.MinSize} до {Search.MaxSize}): ",
                $"Неверное значение. Введите число диапазона " +
                $"[{Search.MinSize}, {Search.MaxSize}]: ",
                Search.IsValidSize);

            var array = new List<int>(n);
            for (int i = 0; i < n; i++)
            {
                int value = ReadInt(
                    $"Введите элемент {i + 1}: ",
                    $"Неверное значение. Введите число диапазона " +
                    $"[{Search.MinValue}, {Search.MaxValue}]: ",
                    Search.IsValidValue);
                array.Add(value);
            }

            int key = ReadInt(
                $"Введите ключ для поиска (от {Search.MinValue} до {Search.MaxValue}): ",
                $"Неверное значение. Введите число диапазона " +
                $"[{Search.MinValue}, {Search.MaxValue}]: ",
                Search.IsValidValue);

            Console.WriteLine();
            Console.WriteLine("Массив: " + string.Join(" ", array));

            int index = Search.SequentialSearch(array, key);
            if (index >= 0)
                Console.WriteLine($"Элемент {key} найден. Индекс: {index}");
            else
                Console.WriteLine($"Элемент {key} не найден.");
        }

        /// <summary>
        /// Запрашивает у пользователя целое число, удовлетворяющее условию isValid.
        /// Повторяет запрос до тех пор, пока не будет введено корректное значение.
        /// </summary>
        private static int ReadInt(string prompt, string rangeError, Func<int, bool> isValid)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine();
                    Console.WriteLine("Ввод данных прерван.");
                    Environment.Exit(1);
                }

                input = input.Trim();

                // Разбор в long: иначе целое число, выходящее за пределы int,
                // было бы отклонено как нецелый ввод.
                if (!long.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture,
                                   out long parsed))
                {
                    Console.WriteLine(IntegerError);
                    continue;
                }

                if (parsed < int.MinValue || parsed > int.MaxValue || !isValid((int)parsed))
                {
                    Console.WriteLine(rangeError);
                    continue;
                }

                return (int)parsed;
            }
        }
    }
}
