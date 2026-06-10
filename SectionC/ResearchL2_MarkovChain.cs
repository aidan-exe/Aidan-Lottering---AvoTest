using System;
using System.Collections.Generic;
using System.IO;

namespace SectionC
{
    class MarkovChain
    {
        // Builds a chain: given a pair of characters, what characters can follow?
        static Dictionary<string, List<char>> BuildChain(List<string> words, int order = 2)
        {
            var chain = new Dictionary<string, List<char>>();

            foreach (string word in words)
            {
                if (word.Length <= order) continue;

                for (int i = 0; i < word.Length - order; i++)
                {
                    string key = word.Substring(i, order);
                    char next  = word[i + order];

                    if (!chain.ContainsKey(key))
                        chain[key] = new List<char>();

                    chain[key].Add(next);
                }
            }

            return chain;
        }

        static string GenerateWord(Dictionary<string, List<char>> chain, List<string> startKeys,
                                   Random rng, int minLength = 4, int maxLength = 10)
        {
            // Pick a random starting key
            string key = startKeys[rng.Next(startKeys.Count)];
            string word = key;

            for (int i = 0; i < maxLength; i++)
            {
                if (!chain.ContainsKey(key)) break;

                var options = chain[key];
                char next = options[rng.Next(options.Count)];
                word += next;

                key = word.Substring(word.Length - key.Length);
            }

            return word.Length >= minLength ? word : null!;
        }

        static List<string> LoadWords(string filePath)
        {
            var words = new List<string>();
            foreach (string line in File.ReadAllLines(filePath))
            {
                string w = line.Trim().ToLower();
                if (!string.IsNullOrEmpty(w)) words.Add(w);
            }
            return words;
        }

        public static void Run()
        {
            Console.WriteLine("=== Markov Chain Name Generator ===\n");
            Console.WriteLine("Choose a word list:");
            Console.WriteLine("1) Names       2) Countries");
            Console.WriteLine("3) Mythical    4) Professions   5) Sports");
            Console.Write("\nChoice: ");

            string fileChoice = Console.ReadLine() ?? "1";
            string fileName = fileChoice switch
            {
                "2" => "countries.csv",
                "3" => "mythical.csv",
                "4" => "professions.csv",
                "5" => "sports.csv",
                _   => "names.csv"
            };

            Console.Write("Markov chain order (1-3, default 2): ");
            string orderInput = Console.ReadLine() ?? "2";
            int order = int.TryParse(orderInput, out int o) && o >= 1 && o <= 3 ? o : 2;

            Console.Write("How many words to generate? ");
            string countInput = Console.ReadLine() ?? "10";
            int count = int.TryParse(countInput, out int c) && c > 0 ? c : 10;

            string path = Path.Combine("Data", fileName);
            List<string> words = LoadWords(path);

            if (words.Count == 0)
            {
                Console.WriteLine("No words loaded.");
                return;
            }

            var chain     = BuildChain(words, order);
            var startKeys = new List<string>(chain.Keys);
            var rng       = new Random();

            Console.WriteLine($"\nGenerating {count} words from {fileName} (order {order}):\n");

            int generated = 0;
            int attempts  = 0;

            while (generated < count && attempts < count * 20)
            {
                string word = GenerateWord(chain, startKeys, rng);
                if (word != null)
                {
                    Console.WriteLine($"  {word}");
                    generated++;
                }
                attempts++;
            }

            if (generated == 0)
                Console.WriteLine("Could not generate words. Try a lower order.");
        }
    }
}