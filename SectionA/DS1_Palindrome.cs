using System;
using System.Collections.Generic;

namespace SectionA
{
    class Palindrome
    {
        static bool IsPalindrome(string input)
        {
            // Normalize: lowercase and strip spaces
            string cleaned = input.ToLower().Replace(" ", "");

            // Push all characters onto a stack
            Stack<char> stack = new Stack<char>();
            foreach (char c in cleaned)
                stack.Push(c);

            // Pop characters (reversed) and compare to original
            foreach (char c in cleaned)
            {
                if (stack.Pop() != c)
                    return false;
            }

            return true;
        }

        public static void Run()
        {
            Console.WriteLine("=== Palindrome Checker ===");
            Console.Write("Enter a word or phrase: ");
            string input = Console.ReadLine() ?? "";

            Console.WriteLine(IsPalindrome(input) ? "Yes" : "No");
        }
    }
}