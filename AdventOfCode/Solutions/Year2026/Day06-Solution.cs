using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(06, 2026, "Obscured Airfield")]
    class Day06 : ASolution
    {
        Dictionary<int, HashSet<int>> lights = new();
        DefaultDictionary<int, MaxDictionary<int>> dists = new();
        List<int> corners = new();
        public Day06() : base()
        {
            foreach(string line in Input.SplitByNewline())
            {
                var c = line.Split('-', ',');
                int b = int.Parse(c[0]);
                if (!lights.ContainsKey(b)) lights[b] = new();
                foreach (var l in c[1..])
                {
                    int o = int.Parse(l);
                    if (!lights.ContainsKey(o)) lights[o] = new();
                    lights[b].Add(o);
                    lights[o].Add(b);
                }
            }
        }

        protected override object SolvePartOne()
        {
            
            foreach (var kvp in lights.Where(a => a.Value.Count == 2))
            {
                (int k, var v) = (kvp.Key, kvp.Value);
                dists[k] = GetDists(k);
                corners.Add(k);
            }

            foreach(var k in dists.First().Value.KeyList(true))
            {
                if (dists.Select(a => a.Value[k]).Distinct().Count() == 1) return k;
            }

            return "No Result Found";
        }

        protected override object SolvePartTwo()
        {
            for (int k = 1; k <= 3; k++)
            {
                dists[k] = GetDists(k);
            }

            var n1 = dists[1][2026];
            var n2 = dists[2][2026];
            var n3 = dists[3][2026];
            dists[2026] = GetDists(2026);

            Coordinate2D p1 = (47, 30);
            Coordinate2D p2 = (29, 59);
            Coordinate2D p3 = (56, 35);


            var s1 = p1.ManDistSquareEdge(n1);
            var s2 = p2.ManDistSquareEdge(n2);
            var s3 = p3.ManDistSquareEdge(n3);

            var z1 = dists[1].Where(a => a.Value == n1).Select(a => a.Key);
            var z2 = dists[2].Where(a => a.Value == n2).Select(a => a.Key);
            var z3 = dists[3].Where(a => a.Value == n3).Select(a => a.Key);

            var pospoints = s1.Intersect(s2).Intersect(s3);

            var otherLights = z1.Intersect(z2).Intersect(z3).ToArray();

            int cornerToUse = -1;
            foreach (var c in corners)
            {
                if (dists[c][otherLights[0]] == dists[c][otherLights[1]]) continue;
                cornerToUse = c;
                break;
            }

            var c1 = p1.ManDistSquareEdge(dists[1][cornerToUse]);
            var c2 = p2.ManDistSquareEdge(dists[2][cornerToUse]);
            var c3 = p3.ManDistSquareEdge(dists[3][cornerToUse]);

            var cornerCoords = c1.Intersect(c2).Intersect(c3).ToList() ;

            foreach(var cor in cornerCoords)
            {
                foreach(var pos in pospoints)
                {
                    if (pos.ManDistance(cor) == dists[cornerToUse][2026]) return $"{pos.x},{pos.y}";
                }
            }
            return "No Result Found";
        }

        private MaxDictionary<int> GetDists(int k)
        {
            MaxDictionary<int> res = new();
            var v = lights[k];
            res[k] = 0;
            HashSet<int> visited = new();
            visited.Add(k);
            Queue<(int, int)> toVisit = new();
            foreach (var n in v) toVisit.Enqueue((n, 1));

            while (toVisit.TryDequeue(out var tmp))
            {
                (int cur, int depth) = tmp;
                if (visited.Contains(cur))
                {
                    if (res[cur] > depth) res[cur] = depth;
                    continue;
                }
                res[cur] = depth;
                visited.Add(cur);

                foreach (var n in lights[cur])
                {
                    if (!visited.Contains(n)) toVisit.Enqueue((n, depth + 1));
                }
            }

            return res;
        }

    }
}
