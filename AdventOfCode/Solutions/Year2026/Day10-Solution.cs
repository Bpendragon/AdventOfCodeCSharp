using System.Collections.Generic;
using System.Data;
using System.Linq;

using static AdventOfCode.Solutions.Utilities;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(10, 2026, "Icy Expanse")]
    class Day10 : ASolution
    {
        List<Dictionary<Coordinate2D, char>> maps = new();
        List<Dictionary<Coordinate2D, int>> distMaps = new(); //Measuring distance from shelter
        Dictionary<string, HashSet<(Coordinate2D start, Coordinate2D goal)>> targets = new();

        public Day10() : base()
        {
            foreach (var g in Input.SplitByDoubleNewline())
            {
                (var m, _, _) = g.GenerateMap(false);
                maps.Add(m);
            }
        }

        protected override object SolvePartOne()
        {
            long prod = 1;

            foreach (var m in maps)
            {
                var d = new Dictionary<Coordinate2D, int>();
                long sum = 0;
                foreach (var r in m.Where(a => a.Value == 'S'))
                {

                    var loc = r.Key;
                    Stack<(Coordinate2D, int)> stack = new();
                    HashSet<Coordinate2D> visited = new();
                    stack.Push((loc, 0));

                    while (stack.TryPop(out var res))
                    {
                        (var cur, var steps) = res;
                        visited.Add(cur);
                        d[cur] = steps;

                        if (m[cur] == '@') sum += steps;

                        foreach (var n in cur.Neighbors())
                        {
                            if (m.GetValueOrDefault(cur, '#') != '#' && !visited.Contains(n))
                            {
                                stack.Push((n, steps + 1));
                            }
                        }
                    }

                }
                distMaps.Add(d);
                prod *= sum;
            }


            return prod;
        }

        protected override object SolvePartTwo()
        {
            long prod = 1;
            for (int i = 0; i < maps.Count; i++)
            {
                prod *= SillyStar(maps[i], distMaps[i]);
            }

            return prod;
        }

        public int SillyStar(Dictionary<Coordinate2D, char> m, Dictionary<Coordinate2D, int> dists)
        {
            HashSet<Coordinate2D> starts = m.Where(a => a.Value == '@').Select(a => a.Key).ToHashSet();
            HashSet<Coordinate2D> goals = m.Where(a => a.Value == 'S').Select(a => a.Key).ToHashSet();

            PriorityQueue<HashSet<Coordinate2D>, int> heap = new();
            var g_score = new Dictionary<HashSet<Coordinate2D>, int>(HashSet<Coordinate2D>.CreateSetComparer());
            g_score[starts] = 0;

            heap.Enqueue(starts, H(starts, dists));

            while (heap.TryDequeue(out var locs, out int _))
            {
                if (locs.SetEquals(goals)) return g_score[locs];

                foreach (var C in Cardinals)
                {
                    var n = MakeMove(m, locs, C);
                    var tentgscore = g_score[locs] + 1;
                    if (tentgscore < g_score.GetValueOrDefault(n, int.MaxValue))
                    {
                        g_score[n] = tentgscore;
                        heap.Enqueue(n, tentgscore + H(n, dists));
                    }
                }

            }

            return -1;
        }

        private int H(HashSet<Coordinate2D> locs, Dictionary<Coordinate2D, int> dists) => locs.Max(a => dists[a]);

        private HashSet<Coordinate2D> MakeMove(Dictionary<Coordinate2D, char> m, HashSet<Coordinate2D> bots, CompassDirection dir)
        {
            HashSet<Coordinate2D> res = new();

            foreach (var b in bots)
            {
                var t = m.GetValueOrDefault(b.Move(dir), '#') == '#' ? b : b.Move(dir);
                res.Add(t);
            }

            return res;
        }
    }
}
