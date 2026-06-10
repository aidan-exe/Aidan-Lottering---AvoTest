using System;
using System.Collections.Generic;
using System.IO;

namespace SectionA
{
    class Contact
    {
        public string FirstName { get; set; } = "";
        public string LastName  { get; set; } = "";
        public override string ToString() => $"{FirstName} {LastName}";
    }

    class Contacts
    {
        // Dictionary gives O(1) average insert, search, delete
        static Dictionary<string, Contact> store = new Dictionary<string, Contact>();

        static string Key(string first, string last) =>
            $"{first.ToLower()}_{last.ToLower()}";

        static void Load()
        {
            string path = Path.Combine("Data", "datastructures2.csv");
            foreach (string line in File.ReadAllLines(path))
            {
                string[] parts = line.Split(';');
                if (parts.Length < 2 || parts[0] == "first_name") continue;

                var c = new Contact
                {
                    FirstName = parts[0].Trim(),
                    LastName  = parts[1].Trim()
                };
                store[Key(c.FirstName, c.LastName)] = c;
            }
            Console.WriteLine($"Loaded {store.Count} contacts.");
        }

        static void Find(string first, string last)
        {
            if (store.TryGetValue(Key(first, last), out Contact? c))
                Console.WriteLine($"Found: {c}");
            else
                Console.WriteLine("Contact not found.");
        }

        static void Add(string first, string last)
        {
            string key = Key(first, last);
            if (store.ContainsKey(key)) { Console.WriteLine("Already exists."); return; }
            store[key] = new Contact { FirstName = first, LastName = last };
            Console.WriteLine($"Added: {first} {last}");
        }

        static void Remove(string first, string last)
        {
            if (store.Remove(Key(first, last)))
                Console.WriteLine($"Removed: {first} {last}");
            else
                Console.WriteLine("Contact not found.");
        }

        static void Edit(string first, string last, string newFirst, string newLast)
        {
            string oldKey = Key(first, last);
            if (!store.ContainsKey(oldKey)) { Console.WriteLine("Contact not found."); return; }
            store.Remove(oldKey);
            store[Key(newFirst, newLast)] = new Contact { FirstName = newFirst, LastName = newLast };
            Console.WriteLine($"Updated to: {newFirst} {newLast}");
        }

        public static void Run()
        {
            Console.WriteLine("=== Contact Records ===");
            Load();

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1) Find  2) Add  3) Remove  4) Edit  5) Back");
                Console.Write("Choice: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("First name: "); string ff = Console.ReadLine() ?? "";
                        Console.Write("Last name: ");  string fl = Console.ReadLine() ?? "";
                        Find(ff, fl);
                        break;
                    case "2":
                        Console.Write("First name: "); string af = Console.ReadLine() ?? "";
                        Console.Write("Last name: ");  string al = Console.ReadLine() ?? "";
                        Add(af, al);
                        break;
                    case "3":
                        Console.Write("First name: "); string rf = Console.ReadLine() ?? "";
                        Console.Write("Last name: ");  string rl = Console.ReadLine() ?? "";
                        Remove(rf, rl);
                        break;
                    case "4":
                        Console.Write("Current first name: "); string ef  = Console.ReadLine() ?? "";
                        Console.Write("Current last name: ");  string el  = Console.ReadLine() ?? "";
                        Console.Write("New first name: ");     string enf = Console.ReadLine() ?? "";
                        Console.Write("New last name: ");      string enl = Console.ReadLine() ?? "";
                        Edit(ef, el, enf, enl);
                        break;
                    case "5":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
