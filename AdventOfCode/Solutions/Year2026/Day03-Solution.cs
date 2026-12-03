using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(03, 2026, "Foggy Forest")]
    class Day03 : ASolution
    {
        Dictionary<Coordinate2D, char> trees = new();
        int maxX;
        int maxY;
        List<Coordinate2D> ordered;
        public Day03() : base()
        {
            (trees, maxX, maxY) = Input.GenerateMap();
            ordered = trees.KeyList().OrderBy(a => a.y).ThenBy(a => a.x).ToList();
        }

        protected override object SolvePartOne()
        {
            int count = 0;
            foreach(var t in ordered)
            {
                var cur = t.Move(E);
                while (cur.x <= maxX)
                {
                    if(trees.ContainsKey(cur))
                    {
                        int l = t.ManDistance(cur);
                        if (trees.ContainsKey(t + (0, l)) && trees.ContainsKey(t + (l, l))) count++;
                    }
                    cur = cur.Move(E);
                }
            }

            return count;
        }

        protected override object SolvePartTwo()
        {
            int count = 0;
            foreach(var c in ordered)
            {
                int x;
                int y = c.y;

                while(y <= maxY)
                {
                    x = c.x + 1;
                    while(x <= maxX)
                    {
                        if(trees.ContainsKey((x, y)))
                        {
                            int dX = x - c.x;
                            int dY = y - c.y;
                            Coordinate2D cur = (x, y);
                            if (trees.ContainsKey(cur + (-dY, dX)) && trees.ContainsKey(c + (-dY, dX))) count++;
                        }
                        x++;
                    }
                    y++;
                }
            }
            return count;
        }
    }
}
