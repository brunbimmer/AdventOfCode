using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonAlgorithms
{
    public sealed record CompressedTokenProgram(string Main, IReadOnlyList<string> Routines);

    public static class TokenRoutineCompressor
    {
        /// <summary>Factors a token stream into named routines subject to serialized length limits.</summary>
        public static bool TryCompress(IReadOnlyList<string> tokens, out CompressedTokenProgram program,
            int maxRoutines = 3, int maxRoutineLength = 20, int maxMainLength = 20, int tokenGroupSize = 1)
        {
            if (maxRoutines < 1 || maxRoutines > 26 || maxRoutineLength < 1 || maxMainLength < 1 || tokenGroupSize < 1)
                throw new ArgumentOutOfRangeException();
            if (tokens.Any(t => string.IsNullOrEmpty(t) || t.Contains(','))) throw new ArgumentException("Tokens must be nonempty and cannot contain commas.");
            var routines = new List<string[]>(); var main = new List<int>(); CompressedTokenProgram answer = null;
            bool Search(int index)
            {
                if (2 * main.Count - 1 > maxMainLength) return false;
                if (index == tokens.Count)
                {
                    if (main.Count == 0) return false;
                    answer = new CompressedTokenProgram(string.Join(",", main.Select(i => (char)('A' + i))),
                        routines.Select(r => string.Join(",", r)).ToArray());
                    return true;
                }
                if (2 * (main.Count + 1) - 1 > maxMainLength) return false;
                for (int r = 0; r < routines.Count; r++)
                {
                    var routine = routines[r];
                    if (index + routine.Length > tokens.Count || !routine.SequenceEqual(tokens.Skip(index).Take(routine.Length))) continue;
                    main.Add(r); if (Search(index + routine.Length)) return true; main.RemoveAt(main.Count - 1);
                }
                if (routines.Count == maxRoutines) return false;
                for (int length = tokenGroupSize; index + length <= tokens.Count; length += tokenGroupSize)
                {
                    string[] routine = tokens.Skip(index).Take(length).ToArray();
                    if (string.Join(",", routine).Length > maxRoutineLength) break;
                    int next = routines.Count; routines.Add(routine); main.Add(next);
                    if (Search(index + length)) return true;
                    main.RemoveAt(main.Count - 1); routines.RemoveAt(routines.Count - 1);
                }
                return false;
            }
            bool found = Search(0); program = answer; return found;
        }
    }
}
