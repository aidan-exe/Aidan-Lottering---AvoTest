using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace SectionB
{
    class Sorting
    {
        // Merge Sort — O(n log n) time, O(n) space
        static void MergeSort(long[] arr, int left, int right)
        {
            if (left >= right) return;

            int mid = (left + right) / 2;
            MergeSort(arr, left, mid);
            MergeSort(arr, mid + 1, right);
            Merge(arr, left, mid, right);
        }

        static void Merge(long[] arr, int left, int mid, int right)
        {
            int leftSize  = mid - left + 1;
            int rightSize = right - mid;

            long[] leftArr  = new long[leftSize];
            long[] rightArr = new long[rightSize];

            for (int i = 0; i < leftSize;  i++) leftArr[i]  = arr[left + i];
            for (int j = 0; j < rightSize; j++) rightArr[j] = arr[mid + 1 + j];

            int l = 0, r = 0, k = left;
            while (l < leftSize && r < rightSize)
            {
                if (leftArr[l] <= rightArr[r])
                    arr[k++] = leftArr[l++];
                else
                    arr[k++] = rightArr[r++];
            }

            while (l < leftSize)  arr[k++] = leftArr[l++];
            while (r < rightSize) arr[k++] = rightArr[r++];
        }

        public static void Run()
        {
            Console.WriteLine("=== Sort Numbers (Merge Sort) ===");

            string path = Path.Combine("Data", "algorithms1.csv");
            var numbers = new List<long>();

            bool firstLine = true;
            foreach (string line in File.ReadAllLines(path))
            {
                if (firstLine) { firstLine = false; continue; } // skip header
                if (long.TryParse(line.Trim(), out long num))
                    numbers.Add(num);
            }

            long[] arr = numbers.ToArray();
            Console.WriteLine($"Loaded {arr.Length} numbers.");

            var sw = Stopwatch.StartNew();
            MergeSort(arr, 0, arr.Length - 1);
            sw.Stop();

            Console.WriteLine($"Sorted in {sw.ElapsedMilliseconds}ms using Merge Sort.\n");

            Console.WriteLine("First 10 numbers:");
            for (int i = 0; i < 10 && i < arr.Length; i++)
                Console.Write($"{arr[i]}  ");

            Console.WriteLine("\n\nLast 10 numbers:");
            for (int i = Math.Max(0, arr.Length - 10); i < arr.Length; i++)
                Console.Write($"{arr[i]}  ");

            Console.WriteLine();
        }
    }
}