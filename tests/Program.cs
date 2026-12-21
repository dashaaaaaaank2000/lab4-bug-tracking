using System;
using System.Collections.Generic;
using Lab3;

int passed = 0;
int failed = 0;

void Check(string name, bool ok)
{
    Console.WriteLine((ok ? "PASS  " : "FAIL  ") + name);
    if (ok) passed++;
    else failed++;
}

void CheckThrows<T>(string name, Action action) where T : Exception
{
    try
    {
        action();
        Check(name + " (исключение не выброшено)", false);
    }
    catch (T)
    {
        Check(name, true);
    }
    catch (Exception ex)
    {
        Check(name + " (неверный тип: " + ex.GetType().Name + ")", false);
    }
}

Console.WriteLine("Проверка последовательного поиска");
Console.WriteLine();

// ---------- Поиск ----------
Check("поиск элемента в середине",
    Search.SequentialSearch(new List<int> { 5, 3, 8, 1, 9 }, 8) == 2);

Check("первое вхождение при дубликатах",
    Search.SequentialSearch(new List<int> { 4, 7, 7, 9 }, 7) == 1);

Check("элемент в начале массива",
    Search.SequentialSearch(new List<int> { 10, 20, 30 }, 10) == 0);

Check("элемент в конце массива",
    Search.SequentialSearch(new List<int> { 10, 20, 30 }, 30) == 2);

Check("элемент отсутствует",
    Search.SequentialSearch(new List<int> { 5, 3, 8, 1, 9 }, 42) == -1);

Check("отрицательные значения",
    Search.SequentialSearch(new List<int> { -5, -1, -8, -3 }, -8) == 2);

Check("граничные значения -100000 и 100000",
    Search.SequentialSearch(new List<int> { Search.MinValue, 0, Search.MaxValue }, Search.MinValue) == 0 &&
    Search.SequentialSearch(new List<int> { Search.MinValue, 0, Search.MaxValue }, Search.MaxValue) == 2);

Check("массив из одного элемента",
    Search.SequentialSearch(new List<int> { 42 }, 42) == 0 &&
    Search.SequentialSearch(new List<int> { 42 }, 7) == -1);

Check("пустой массив",
    Search.SequentialSearch(new List<int>(), 1) == -1);

CheckThrows<ArgumentNullException>("null вместо массива",
    () => Search.SequentialSearch(null!, 1));

// ---------- Проверка допустимых значений ----------
Check("n = 1 допустимо", Search.IsValidSize(1));
Check("n = 1000 допустимо", Search.IsValidSize(1000));
Check("n = 0 недопустимо", !Search.IsValidSize(0));
Check("n = 1001 недопустимо", !Search.IsValidSize(1001));
Check("n = -5 недопустимо", !Search.IsValidSize(-5));

Check("значение -100000 допустимо", Search.IsValidValue(-100000));
Check("значение 100000 допустимо", Search.IsValidValue(100000));
Check("значение 0 допустимо", Search.IsValidValue(0));
Check("значение -100001 недопустимо", !Search.IsValidValue(-100001));
Check("значение 100001 недопустимо", !Search.IsValidValue(100001));

Console.WriteLine();
Console.WriteLine($"Пройдено: {passed}");
Console.WriteLine($"Провалено: {failed}");
Console.WriteLine(failed == 0 ? "ИТОГ: ВСЕ ПРОВЕРКИ ПРОЙДЕНЫ" : "ИТОГ: ЕСТЬ ОШИБКИ");

return failed == 0 ? 0 : 1;
