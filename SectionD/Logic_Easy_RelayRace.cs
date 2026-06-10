using System;
using System.Collections.Generic;

namespace SectionD
{
    class RelayRace
    {
        // Each runner's lap times: first lap = base, each subsequent lap = +1 min
        // runner 0: base=3, runner 1: base=5, runner 2: base=7
        static int LapTime(int runnerBase, int lapNumber)
        {
            return runnerBase + lapNumber; // lapNumber is 0-indexed
        }

        // Use a greedy approach: always assign the next lap to whoever runs it fastest
        static int FastestTime(int totalLaps)
        {
            int[] bases    = { 3, 5, 7 };
            int[] lapsDone = { 0, 0, 0 }; // how many laps each runner has done
            int totalTime  = 0;

            for (int lap = 0; lap < totalLaps; lap++)
            {
                // Find the runner who would run this next lap the fastest
                int bestRunner = 0;
                int bestTime   = int.MaxValue;

                for (int r = 0; r < 3; r++)
                {
                    int time = LapTime(bases[r], lapsDone[r]);
                    if (time < bestTime)
                    {
                        bestTime   = time;
                        bestRunner = r;
                    }
                }

                totalTime += bestTime;
                lapsDone[bestRunner]++;
            }

            return totalTime;
        }

        public static void Run()
        {
            Console.WriteLine("=== Relay Race ===");
            Console.Write("Enter total number of laps: ");

            if (!int.TryParse(Console.ReadLine(), out int laps) || laps <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            int result = FastestTime(laps);
            Console.WriteLine($"Total running time is {result} minutes");
        }
    }
}