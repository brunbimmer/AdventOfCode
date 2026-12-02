using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonAlgorithms
{
    public static class GraphAlgorithms
    {
        public static Dictionary<T, long> ShortestDistances<T>(IEnumerable<T> starts,
            Func<T, IEnumerable<(T Next, long Cost)>> neighbors) where T : notnull
        {
            var distances = starts.Distinct().ToDictionary(start => start, _ => 0L);
            var pending = new PriorityQueue<T, long>();
            foreach (T start in distances.Keys) pending.Enqueue(start, 0);
            while (pending.TryDequeue(out T current, out long distance))
            {
                if (distances[current] != distance) continue;
                foreach (var edge in neighbors(current))
                {
                    if (edge.Cost < 0) throw new ArgumentException("Shortest-path costs must be non-negative.");
                    long candidate = checked(distance + edge.Cost);
                    if (distances.TryGetValue(edge.Next, out long best) && best <= candidate) continue;
                    distances[edge.Next] = candidate; pending.Enqueue(edge.Next, candidate);
                }
            }
            return distances;
        }

        public static IReadOnlyList<T> MaximumClique<T>(IEnumerable<T> vertices,
            Func<T, IEnumerable<T>> neighbors, IComparer<T> comparer = null) where T : notnull
        {
            var nodes = vertices.Distinct().OrderBy(v => v, comparer ?? Comparer<T>.Default).ToArray();
            var index = nodes.Select((node, i) => (node, i)).ToDictionary(p => p.node, p => p.i);
            var edges = nodes.Select(node => neighbors(node).Select(next => index[next]).ToHashSet()).ToArray();
            for (int i = 0; i < nodes.Length; i++)
            {
                edges[i].Remove(i);
                if (edges[i].Any(j => !edges[j].Contains(i))) throw new ArgumentException("Maximum clique requires an undirected graph.");
            }
            var best = Array.Empty<int>(); var current = new List<int>();
            bool Earlier(int[] candidate)
            {
                for (int i = 0; i < candidate.Length; i++)
                    if (candidate[i] != best[i]) return candidate[i] < best[i];
                return false;
            }
            void Search(HashSet<int> possible, HashSet<int> excluded)
            {
                if (current.Count + possible.Count < best.Length) return;
                if (possible.Count == 0 && excluded.Count == 0)
                {
                    int[] candidate = current.OrderBy(i => i).ToArray();
                    if (candidate.Length > best.Length || candidate.Length == best.Length && Earlier(candidate))
                        best = candidate;
                    return;
                }
                int pivot = possible.Concat(excluded).OrderByDescending(v => edges[v].Count(possible.Contains)).FirstOrDefault(-1);
                foreach (int vertex in possible.Where(v => pivot < 0 || !edges[pivot].Contains(v)).OrderBy(v => v).ToArray())
                {
                    current.Add(vertex);
                    Search(possible.Where(edges[vertex].Contains).ToHashSet(), excluded.Where(edges[vertex].Contains).ToHashSet());
                    current.RemoveAt(current.Count - 1); possible.Remove(vertex); excluded.Add(vertex);
                    if (current.Count + possible.Count < best.Length) break;
                }
            }
            Search(Enumerable.Range(0, nodes.Length).ToHashSet(), new HashSet<int>());
            return best.Select(i => nodes[i]).ToArray();
        }

        public static Dictionary<T, int> BreadthFirstDistances<T>(T start, Func<T, IEnumerable<T>> neighbors) where T : notnull
        {
            var distances = new Dictionary<T, int> { [start] = 0 };
            var pending = new Queue<T>();
            pending.Enqueue(start);
            while (pending.Count > 0)
            {
                T current = pending.Dequeue();
                foreach (T next in neighbors(current))
                    if (distances.TryAdd(next, distances[current] + 1)) pending.Enqueue(next);
            }
            return distances;
        }

        public static long ShortestPathCost<T>(T start, Func<T, bool> isGoal,
            Func<T, IEnumerable<(T Next, long Cost)>> neighbors, Func<T, long> heuristic = null) where T : notnull
        {
            var distances = new Dictionary<T, long> { [start] = 0 };
            var pending = new PriorityQueue<(T State, long Cost), long>();
            pending.Enqueue((start, 0), heuristic?.Invoke(start) ?? 0);
            while (pending.TryDequeue(out var current, out _))
            {
                if (distances[current.State] != current.Cost) continue;
                if (isGoal(current.State)) return current.Cost;
                foreach (var edge in neighbors(current.State))
                {
                    if (edge.Cost < 0) throw new ArgumentException("Shortest-path costs must be non-negative.");
                    long cost = checked(current.Cost + edge.Cost);
                    if (distances.TryGetValue(edge.Next, out long previous) && previous <= cost) continue;
                    distances[edge.Next] = cost;
                    pending.Enqueue((edge.Next, cost), checked(cost + (heuristic?.Invoke(edge.Next) ?? 0)));
                }
            }
            throw new InvalidOperationException("The destination is unreachable.");
        }

        public static IReadOnlyList<T> TopologicalSort<T>(IEnumerable<T> nodes,
            Func<T, IEnumerable<T>> prerequisites, IComparer<T> comparer = null) where T : notnull
        {
            var dependencies = nodes.Distinct().ToDictionary(node => node, node => prerequisites(node).ToHashSet());
            var dependents = dependencies.Keys.ToDictionary(node => node, _ => new List<T>());
            foreach (var entry in dependencies)
                foreach (T prerequisite in entry.Value)
                {
                    if (!dependents.ContainsKey(prerequisite)) throw new ArgumentException("A prerequisite is missing from the graph.");
                    dependents[prerequisite].Add(entry.Key);
                }
            var ready = new SortedSet<T>(dependencies.Where(entry => entry.Value.Count == 0).Select(entry => entry.Key), comparer);
            var result = new List<T>();
            while (ready.Count > 0)
            {
                T current = ready.Min;
                ready.Remove(current);
                result.Add(current);
                foreach (T next in dependents[current])
                {
                    dependencies[next].Remove(current);
                    if (dependencies[next].Count == 0) ready.Add(next);
                }
            }
            if (result.Count != dependencies.Count) throw new InvalidOperationException("The dependency graph contains a cycle.");
            return result;
        }
    }
}
