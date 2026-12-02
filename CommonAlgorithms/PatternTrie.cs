using System;
using System.Collections.Generic;
using System.Numerics;

namespace CommonAlgorithms
{
    public sealed class PatternTrie
    {
        private sealed class Node { public readonly Dictionary<char, Node> Children = new(); public bool Terminal; }
        private readonly Node root = new();
        public PatternTrie(IEnumerable<string> patterns)
        {
            foreach (string pattern in patterns)
            {
                if (string.IsNullOrEmpty(pattern)) throw new ArgumentException("Patterns must be nonempty.");
                var node = root;
                foreach (char c in pattern)
                {
                    if (!node.Children.TryGetValue(c, out var next)) node.Children[c] = next = new Node();
                    node = next;
                }
                node.Terminal = true;
            }
        }
        public BigInteger CountCompositions(string text)
        {
            var ways = new BigInteger[text.Length + 1]; ways[text.Length] = 1;
            for (int start = text.Length - 1; start >= 0; start--)
            {
                var node = root;
                for (int end = start; end < text.Length && node.Children.TryGetValue(text[end], out node); end++)
                    if (node.Terminal) ways[start] += ways[end + 1];
            }
            return ways[0];
        }
    }
}
