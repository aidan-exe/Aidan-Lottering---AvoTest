using System;

namespace SectionD
{
    class SumOfPrimes
    {
        // Sieve of Eratosthenes — most efficient way to find all primes up to N
        static long SumPrimesBelow(int limit)
        {
            bool[] isComposite = new bool[limit];
            // isComposite[i] = true means i is NOT prime
            // 0 and 1 are not prime
            isComposite[0] = true;
            isComposite[1] = true;

            for (int i = 2; i * i < limit; i++)
            {
                if (!isComposite[i])
                {
                    // Mark all multiples of i as composite
                    for (int j = i * i; j < limit; j += i)
                        isComposite[j] = true;
                }
            }

            long sum = 0;
            for (int i = 2; i < limit; i++)
            {
                if (!isComposite[i])
                    sum += i;
            }

            return sum;
        }

        public static void Run()
        {
            Console.WriteLine("=== Sum of Primes Below 2,000,000 ===");
            Console.WriteLine("Calculating...");

            long result = SumPrimesBelow(2_000_000);
            Console.WriteLine($"Sum of all primes below 2,000,000: {result}");
        }
    }
}