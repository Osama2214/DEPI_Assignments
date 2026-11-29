using System;
using System.Collections;
using System.Collections.Generic;

// Question 2: Generic Range<T>
class Range<T> where T : IComparable<T>
{
    public T Min { get; }
    public T Max { get; }

    public Range(T min, T max)
    {
        if (min.CompareTo(max) > 0)
            throw new ArgumentException("Minimum value must be less than or equal to maximum value.");

        Min = min;
        Max = max;
    }

    public bool IsInRange(T value)
    {
        return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
    }

    public T Length()
    {
        // dynamic lets us subtract any numeric type (int, double, decimal, ...)
        dynamic max = Max;
        dynamic min = Min;
        return (T)(max - min);
    }
}

// Question 5: FixedSizeList<T>
class FixedSizeList<T>
{
    private readonly T[] _items;
    private int _count;

    public int Capacity { get; }
    public int Count => _count;

    public FixedSizeList(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.");

        Capacity = capacity;
        _items = new T[capacity];
    }

    public void Add(T item)
    {
        if (_count == Capacity)
            throw new InvalidOperationException($"The list is full. Capacity is {Capacity}.");

        _items[_count] = item;
        _count++;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= _count)
            throw new IndexOutOfRangeException($"Invalid index {index}. Valid indices are from 0 to {_count - 1}.");

        return _items[index];
    }
}

class Program
{
    // Question 1: Optimized Bubble Sort
    // The optimization: if no swap happens in a full pass, the array is already sorted,
    // so we stop early. The best case (already sorted array) becomes O(n).
    // Also, after each pass the largest element is in its place, so the inner loop
    // checks one element less every time (n - 1 - i).
    static void OptimizedBubbleSort(int[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;

                    swapped = true;
                }
            }

            // Stop if the array is already sorted
            if (!swapped)
                break;
        }
    }

    // Question 3: Reverse an ArrayList in-place without using Reverse
    static void ReverseArrayList(ArrayList list)
    {
        int left = 0;
        int right = list.Count - 1;

        while (left < right)
        {
            object? temp = list[left];
            list[left] = list[right];
            list[right] = temp;

            left++;
            right--;
        }
    }

    // Question 4: Return a new list that contains only the even numbers
    static List<int> GetEvenNumbers(List<int> numbers)
    {
        List<int> evenNumbers = new List<int>();

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                evenNumbers.Add(number);
        }

        return evenNumbers;
    }

    // Question 6: Index of the first non-repeated character, or -1
    static int FirstNonRepeatedCharIndex(string text)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>();

        foreach (char c in text)
        {
            if (counts.ContainsKey(c))
                counts[c]++;
            else
                counts[c] = 1;
        }

        for (int i = 0; i < text.Length; i++)
        {
            if (counts[text[i]] == 1)
                return i;
        }

        return -1;
    }

    static void Main()
    {
        // Question 1
        Console.WriteLine("--- Question 1: Optimized Bubble Sort ---");
        int[] numbers = { 64, 34, 25, 12, 22, 11, 90 };
        OptimizedBubbleSort(numbers);
        Console.WriteLine("Sorted array: " + string.Join(" ", numbers));

        // Question 2
        Console.WriteLine("\n--- Question 2: Range<T> ---");
        Range<int> intRange = new Range<int>(10, 20);
        Console.WriteLine($"Is 15 in range [10, 20]? {intRange.IsInRange(15)}");
        Console.WriteLine($"Is 25 in range [10, 20]? {intRange.IsInRange(25)}");
        Console.WriteLine($"Length of range: {intRange.Length()}");

        Range<double> doubleRange = new Range<double>(1.5, 4.0);
        Console.WriteLine($"Is 2.5 in range [1.5, 4.0]? {doubleRange.IsInRange(2.5)}");
        Console.WriteLine($"Length of range: {doubleRange.Length()}");

        // Question 3
        Console.WriteLine("\n--- Question 3: Reverse ArrayList ---");
        ArrayList arrayList = new ArrayList { 1, "Two", 3.0, 'F', 5 };
        Console.WriteLine("Before: " + string.Join(" ", arrayList.ToArray()));
        ReverseArrayList(arrayList);
        Console.WriteLine("After:  " + string.Join(" ", arrayList.ToArray()));

        // Question 4
        Console.WriteLine("\n--- Question 4: Even Numbers ---");
        List<int> list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        List<int> evens = GetEvenNumbers(list);
        Console.WriteLine("Even numbers: " + string.Join(" ", evens));

        // Question 5
        Console.WriteLine("\n--- Question 5: FixedSizeList<T> ---");
        FixedSizeList<string> fixedList = new FixedSizeList<string>(3);
        fixedList.Add("Ahmed");
        fixedList.Add("Mona");
        fixedList.Add("Omar");
        Console.WriteLine($"Element at index 1: {fixedList.Get(1)}");

        try
        {
            fixedList.Add("Sara");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            fixedList.Get(5);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Question 6
        Console.WriteLine("\n--- Question 6: First Non-Repeated Character ---");
        Console.WriteLine($"\"swiss\" -> {FirstNonRepeatedCharIndex("swiss")}");
        Console.WriteLine($"\"leetcode\" -> {FirstNonRepeatedCharIndex("leetcode")}");
        Console.WriteLine($"\"aabb\" -> {FirstNonRepeatedCharIndex("aabb")}");
    }
}
