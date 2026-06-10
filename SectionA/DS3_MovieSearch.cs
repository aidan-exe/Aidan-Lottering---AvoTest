using System;
using System.IO;

namespace SectionA
{
    // AVL Tree node — stores height for self-balancing
    class AVLNode
    {
        public string Title;
        public AVLNode? Left, Right;
        public int Height;
        public AVLNode(string title) { Title = title; Height = 1; }
    }

    class MovieAVL
    {
        AVLNode? root;

        // ── Helpers ──────────────────────────────────────────────────────────

        static int Height(AVLNode? n) => n?.Height ?? 0;

        static int BalanceFactor(AVLNode? n) =>
            n == null ? 0 : Height(n.Left) - Height(n.Right);

        static void UpdateHeight(AVLNode n) =>
            n.Height = 1 + Math.Max(Height(n.Left), Height(n.Right));

        // ── Rotations ────────────────────────────────────────────────────────

        //        y                x
        //       / \              / \
        //      x   C    →      A   y
        //     / \                 / \
        //    A   B               B   C
        static AVLNode RotateRight(AVLNode y)
        {
            AVLNode x = y.Left!;
            AVLNode? B = x.Right;

            x.Right = y;
            y.Left  = B;

            UpdateHeight(y);
            UpdateHeight(x);
            return x;
        }

        //      x                  y
        //     / \                / \
        //    A   y      →       x   C
        //       / \            / \
        //      B   C          A   B
        static AVLNode RotateLeft(AVLNode x)
        {
            AVLNode y = x.Right!;
            AVLNode? B = y.Left;

            y.Left  = x;
            x.Right = B;

            UpdateHeight(x);
            UpdateHeight(y);
            return y;
        }

        // ── Rebalance after insert ────────────────────────────────────────────

        static AVLNode Balance(AVLNode n)
        {
            UpdateHeight(n);
            int bf = BalanceFactor(n);

            // Left-heavy
            if (bf > 1)
            {
                if (BalanceFactor(n.Left) < 0)       // Left-Right case
                    n.Left = RotateLeft(n.Left!);
                return RotateRight(n);               // Left-Left case
            }

            // Right-heavy
            if (bf < -1)
            {
                if (BalanceFactor(n.Right) > 0)      // Right-Left case
                    n.Right = RotateRight(n.Right!);
                return RotateLeft(n);                // Right-Right case
            }

            return n; // already balanced
        }

        // ── Insert ───────────────────────────────────────────────────────────

        public void Insert(string title) => root = Insert(root, title);

        static AVLNode Insert(AVLNode? node, string title)
        {
            if (node == null) return new AVLNode(title);

            int cmp = string.Compare(title, node.Title, StringComparison.Ordinal);
            if      (cmp < 0) node.Left  = Insert(node.Left,  title);
            else if (cmp > 0) node.Right = Insert(node.Right, title);
            // duplicate titles are ignored

            return Balance(node);
        }

        // ── Search (iterative — no recursion needed) ─────────────────────────

        public bool Search(string title)
        {
            AVLNode? node = root;
            while (node != null)
            {
                int cmp = string.Compare(title, node.Title, StringComparison.Ordinal);
                if      (cmp == 0) return true;
                else if (cmp  < 0) node = node.Left;
                else               node = node.Right;
            }
            return false;
        }
    }

    class MovieSearch
    {
        public static void Run()
        {
            Console.WriteLine("=== Movie Search (AVL Tree) ===");
            Console.WriteLine("Loading movies...");

            string path = Path.Combine("Data", "datastructures3.csv");
            var avl = new MovieAVL();
            int count = 0;

            foreach (string line in File.ReadAllLines(path, System.Text.Encoding.Latin1))
            {
                string title = line.Trim();
                if (count == 0) { count++; continue; } // skip header
                if (!string.IsNullOrEmpty(title))
                    avl.Insert(title);
                count++;
            }

            Console.WriteLine($"Loaded {count - 1} movies.\n");

            while (true)
            {
                Console.Write("Search title (or 'back'): ");
                string query = Console.ReadLine() ?? "";
                if (query.ToLower() == "back") break;

                Console.WriteLine(avl.Search(query)
                    ? $"Found: \"{query}\""
                    : $"Not found: \"{query}\"");
            }
        }
    }
}