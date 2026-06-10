using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║      PRACTICAL ASSESSMENT MENU       ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  SECTION A — Data Structures         ║");
            Console.WriteLine("║   A1. Palindrome Checker             ║");
            Console.WriteLine("║   A2. Contact Records (CRUD)         ║");
            Console.WriteLine("║   A3. Movie Search (BST)             ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  SECTION B — Algorithms              ║");
            Console.WriteLine("║   B1. Average Calculator             ║");
            Console.WriteLine("║   B2. Sort Numbers (Merge Sort)      ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  SECTION C — Research                ║");
            Console.WriteLine("║   C1. Sum of Large Numbers           ║");
            Console.WriteLine("║   C2. Markov Chain Name Generator    ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  SECTION D — Logic                   ║");
            Console.WriteLine("║   D1. Relay Race (Easy)              ║");
            Console.WriteLine("║   D2. Sum of Primes (Medium)         ║");
            Console.WriteLine("║   D3. Travelling Salesman (Hard)     ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║   0.  Exit                           ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("\nEnter choice: ");

            string choice = Console.ReadLine()?.Trim().ToUpper() ?? "";

            Console.WriteLine();
            switch (choice)
            {
                case "A1": SectionA.Palindrome.Run();        break;
                case "A2": SectionA.Contacts.Run();          break;
                case "A3": SectionA.MovieSearch.Run();       break;
                case "B1": SectionB.Average.Run();           break;
                case "B2": SectionB.Sorting.Run();           break;
                case "C1": SectionC.LargeSum.Run();          break;
                case "C2": SectionC.MarkovChain.Run();       break;
                case "D1": SectionD.RelayRace.Run();         break;
                case "D2": SectionD.SumOfPrimes.Run();       break;
                case "D3": SectionD.TravellingSalesman.Run(); break;
                case "0":  running = false;                  break;
                default:
                    Console.WriteLine("Invalid choice. Press any key to try again.");
                    Console.ReadKey();
                    break;
            }

            if (running && choice != "0")
            {
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("Goodbye!");
    }
}