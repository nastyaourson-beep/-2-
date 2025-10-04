using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1. Объявить массив целых чисел размером 10 элементов
        int[] array = new int[10];

        // 2. Инициализировать массив из 5 элементов значениями от 1 до 5
        for (int i = 0; i < 5; i++)
        {
            array[i] = i + 1;
        }

        Console.WriteLine("Исходный массив:");

        // 3. Вывести все элементы массива на экран
        // В одну строку
        Console.Write("В одну строку: ");
        foreach (int num in array)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();

        // Построчно
        Console.WriteLine("Построчно:");
        foreach (int num in array)
        {
            Console.WriteLine(num);
        }

        // 4. Найти минимальный элемент массива
        int min = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] < min)
                min = array[i];
        }
        Console.WriteLine($"Минимальный элемент: {min}");

        // 5. Найти максимальный элемент массива
        int max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max)
                max = array[i];
        }
        Console.WriteLine($"Максимальный элемент: {max}");

        // 6. Вычислить сумму всех элементов массива
        int sum = 0;
        foreach (int num in array)
        {
            sum += num;
        }
        Console.WriteLine($"Сумма элементов: {sum}");

        // 7. Вычислить среднее арифметическое элементов массива
        double average = (double)sum / array.Length;
        Console.WriteLine($"Среднее арифметическое: {average:F2}");

        // 8. Подсчитать количество положительных чисел в массиве
        int positiveCount = array.Count(num => num > 0);
        Console.WriteLine($"Количество положительных чисел: {positiveCount}");

        // 9. Подсчитать количество отрицательных чисел в массиве
        int negativeCount = array.Count(num => num < 0);
        Console.WriteLine($"Количество отрицательных чисел: {negativeCount}");

        // 10. Проверить, есть ли в массиве заданное число
        int searchNumber = 3;
        bool containsNumber = array.Contains(searchNumber);
        Console.WriteLine($"Массив содержит число {searchNumber}: {containsNumber}");

        // 11. Развернуть массив (элементы в обратном порядке)
        int[] reversedArray = new int[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            reversedArray[i] = array[array.Length - 1 - i];
        }
        Console.WriteLine("Развернутый массив: " + string.Join(" ", reversedArray));

        // 12. Скопировать один массив в другой (независимая копия)
        int[] copiedArray = new int[array.Length];
        Array.Copy(array, copiedArray, array.Length);
        Console.WriteLine("Скопированный массив: " + string.Join(" ", copiedArray));

        // 13. Отсортировать массив по возрастанию
        int[] sortedAsc = new int[array.Length];
        Array.Copy(array, sortedAsc, array.Length);
        Array.Sort(sortedAsc);
        Console.WriteLine("Отсортированный по возрастанию: " + string.Join(" ", sortedAsc));

        // 14. Отсортировать массив по убыванию
        int[] sortedDesc = new int[array.Length];
        Array.Copy(array, sortedDesc, array.Length);
        Array.Sort(sortedDesc);
        Array.Reverse(sortedDesc);
        Console.WriteLine("Отсортированный по убыванию: " + string.Join(" ", sortedDesc));

        // 15. Найти второй по величине элемент массива
        int secondMax = FindSecondMax(array);
        Console.WriteLine($"Второй максимум: {secondMax}");

        // 16. Удалить все нулевые элементы из массива
        int[] withoutZeros = array.Where(x => x != 0).ToArray();
        Console.WriteLine("Без нулевых элементов: " + string.Join(" ", withoutZeros));

        // 17.Сдвинуть элементы массива на 1 позицию вправо (циклический сдвиг)
        int[] shiftedRight = new int[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            shiftedRight[(i + 1) % array.Length] = array[i];
        }
        Console.WriteLine("Сдвиг вправо: " + string.Join(" ", shiftedRight));

        // 18. Сдвинуть элементы массива на 1 позицию влево (циклический сдвиг)
        int[] shiftedLeft = new int[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            shiftedLeft[i] = array[(i + 1) % array.Length];
        }
        Console.WriteLine("Сдвиг влево: " + string.Join(" ", shiftedLeft));

        // 19. Объединить два массива в один
        int[] array2 = { 6, 7, 8, 9, 10 };
        int[] concatenated = array.Concat(array2).ToArray();
        Console.WriteLine("Объединенный массив: " + string.Join(" ", concatenated));

        // 20. Найти пересечение двух массивов
        int[] intersection = array.Intersect(array2).ToArray();
        Console.WriteLine("Пересечение массивов: " + string.Join(" ", intersection));

        // 21. Получить массив уникальных элементов
        int[] unique = array.Distinct().ToArray();
        Console.WriteLine("Уникальные элементы: " + string.Join(" ", unique));

        // 22. Подсчитать количество вхождений каждого элемента
        var frequency = array.GroupBy(x => x)
                            .ToDictionary(g => g.Key, g => g.Count());
        Console.WriteLine("Частоты элементов:");
        foreach (var item in frequency)
        {
            Console.WriteLine($"{item.Key}: {item.Value} раз(а)");
        }

        // 23. Сформировать новый массив, содержащий только чётные элементы
        int[] evenNumbers = array.Where(x => x % 2 == 0).ToArray();
        Console.WriteLine("Четные элементы: " + string.Join(" ", evenNumbers));

        // 24. Сложить два массива поэлементно
        int[] arrayA = { 1, 2, 3, 4, 5 };
        int[] arrayB = { 5, 4, 3, 2, 1 };
        int[] sumArray = new int[Math.Min(arrayA.Length, arrayB.Length)];
        for (int i = 0; i < sumArray.Length; i++)
        {
            sumArray[i] = arrayA[i] + arrayB[i];
        }
        Console.WriteLine("Сумма массивов: " + string.Join(" ", sumArray));

        // 25. Реализовать сортировку пузырьком
        int[] bubbleSorted = new int[array.Length];
        Array.Copy(array, bubbleSorted, array.Length);
        BubbleSort(bubbleSorted);
        Console.WriteLine("Сортировка пузырьком: " + string.Join(" ", bubbleSorted));
    }

    // Метод для нахождения второго максимума
    static int FindSecondMax(int[] arr)
    {
        if (arr.Length < 2) return arr[0];

        int first = int.MinValue;
        int second = int.MinValue;

        foreach (int num in arr)
        {
            if (num > first)
            {
                second = first;
                first = num;
            }
            else if (num > second && num != first)
            {
                second = num;
            }
        }

        return second;
    }

    // Метод сортировки пузырьком
    static void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    // Меняем элементы местами
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
}
