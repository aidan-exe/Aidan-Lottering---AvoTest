using System;
using System.IO;
using System.Numerics;

namespace SectionC
{
    class LargeSum
    {
        public static void Run()
        {
            Console.WriteLine("=== Sum of Large Numbers ===");

            string path = Path.Combine("Data", "researchlv1.csv");
            BigInteger total = BigInteger.Zero;
            int count = 0;

            foreach (string line in File.ReadAllLines(path))
            {
                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                if (BigInteger.TryParse(trimmed, out BigInteger num))
                {
                    total += num;
                    count++;
                }
            }

            Console.WriteLine($"Numbers summed: {count}");
            Console.WriteLine($"Total: {total}");

            // Display the first 10 digits
            string result = total.ToString();
            Console.WriteLine($"First 10 digits: {result.Substring(0, Math.Min(10, result.Length))}");
        }
    }
}