using System;
using System.Collections.Generic;

namespace SectionB
{
    class Average
    {
        public static void Run()
        {
            Console.WriteLine("=== Average Calculator ===");
            Console.WriteLine("Enter numbers one per line. Type 'done' when finished.\n");

            var numbers = new List<double>();

            while (true)
            {
                Console.Write("Enter number: ");
                string input = Console.ReadLine() ?? "";

                if (input.ToLower() == "done") break;

                if (double.TryParse(input, out double num))
                    numbers.Add(num);
                else
                    Console.WriteLine("Invalid number, try again.");
            }

            if (numbers.Count == 0)
            {
                Console.WriteLine("No numbers entered.");
                return;
            }

            double sum = 0;
            foreach (double n in numbers)
                sum += n;

            double average = sum / numbers.Count;
            Console.WriteLine($"\nCount:   {numbers.Count}");
            Console.WriteLine($"Sum:     {sum}");
            Console.WriteLine($"Average: {average}");
        }
    }
}