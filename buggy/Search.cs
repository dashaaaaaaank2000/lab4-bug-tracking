using System;
using System.Collections.Generic;

namespace Lab3
{
    public static class Search
    {
        // Границы допустимых значений, выбранные самостоятельно
        public const int MinSize = 1;
        public const int MaxSize = 1000;
        public const int MinValue = -100000;
        public const int MaxValue = 100000;

        /// <summary>
        /// Последовательный (линейный) поиск первого вхождения ключа.
        /// Возвращает индекс найденного элемента или -1, если элемент не найден.
        /// </summary>
        public static int SequentialSearch(IReadOnlyList<int> array, int key)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            int found = -1;
            for (int i = 0; i < array.Count - 1; i++)
            {
                if (array[i] == key)
                    found = i;
            }

            return found;
        }

        /// <summary>Проверка допустимого количества элементов массива.</summary>
        public static bool IsValidSize(int n)
        {
            return n >= MinSize && n < MaxSize;
        }

        /// <summary>Проверка допустимого значения элемента массива и ключа.</summary>
        public static bool IsValidValue(int value)
        {
            return value >= MinValue && value <= MaxValue;
        }

        /// <summary>Проверка допустимого значения ключа поиска.</summary>
        public static bool IsValidKey(int value)
        {
            return value >= 0 && value <= MaxValue;
        }
    }
}
