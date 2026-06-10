using System;
using System.Collections.Generic;

namespace SectionD
{
    class TravellingSalesman
    {
        // 6 cities: A=0, B=1, C=2, D=3, E=4, F=5
        // Tolls provided in order: A-B, A-C, A-D, A-E, A-F, B-C, B-D, B-E, B-F, C-D, C-E, C-F, D-E, D-F, E-F
        static int[,] BuildMatrix(int[] tolls)
        {
            int[,] dist = new int[6, 6];
            int idx = 0;
            for (int i = 0; i < 6; i++)
                for (int j = i + 1; j < 6; j++)
                {
                    dist[i, j] = tolls[idx];
                    dist[j, i] = tolls[idx];
                    idx++;
                }
            return dist;
        }

        // Generate all permutations of cities B-F (A is always start/end)
        static List<int[]> Permutations(int[] cities)
        {
            var result = new List<int[]>();
            Permute(cities, 0, result);
            return result;
        }

        static void Permute(int[] arr, int start, List<int[]> result)
        {
            if (start == arr.Length)
            {
                result.Add((int[])arr.Clone());
                return;
            }
            for (int i = start; i < arr.Length; i++)
            {
                (arr[start], arr[i]) = (arr[i], arr[start]);
                Permute(arr, start + 1, result);
                (arr[start], arr[i]) = (arr[i], arr[start]);
            }
        }

        static string CityName(int i) => ((char)('A' + i)).ToString();

        public static void Run()
        {
            Console.WriteLine("=== Travelling Salesman (6 Cities) ===");
            Console.WriteLine("Enter 15 toll values separated by commas (A-B, A-C, A-D, A-E, A-F, B-C, B-D, B-E, B-F, C-D, C-E, C-F, D-E, D-F, E-F):");
            Console.Write("> ");

            string input = Console.ReadLine() ?? "";
            string[] parts = input.Split(',');

            if (parts.Length != 15)
            {
                Console.WriteLine("Please enter exactly 15 values.");
                return;
            }

            int[] tolls = new int[15];
            for (int i = 0; i < 15; i++)
            {
                if (!int.TryParse(parts[i].Trim(), out tolls[i]))
                {
                    Console.WriteLine($"Invalid value at position {i + 1}.");
                    return;
                }
            }

            int[,] dist = BuildMatrix(tolls);

            // Try all permutations of cities B, C, D, E, F
            int[] cities = { 1, 2, 3, 4, 5 };
            var perms = Permutations(cities);

            int bestCost       = int.MaxValue;
            int[]? bestRoute   = null;

            foreach (int[] perm in perms)
            {
                // Route: A -> perm[0] -> perm[1] -> ... -> perm[4] -> A
                int cost = dist[0, perm[0]];
                for (int i = 0; i < perm.Length - 1; i++)
                    cost += dist[perm[i], perm[i + 1]];
                cost += dist[perm[perm.Length - 1], 0];

                if (cost < bestCost)
                {
                    bestCost  = cost;
                    bestRoute = perm;
                }
            }

            // Print result
            Console.Write("Best route: A ");
            foreach (int c in bestRoute!)
                Console.Write($"{CityName(c)} ");
            Console.WriteLine($"A, {bestCost}");
        }
    }
}