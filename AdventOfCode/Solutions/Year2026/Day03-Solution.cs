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
        int p1;
        int p2;
        public Day03() : base()
        {
            (trees, maxX, maxY) = Input.GenerateMap();
            p1 = 0;
            p2 = 0;

            foreach (var c in trees.KeyList().OrderBy(a => a.y).ThenBy(a => a.x))
            {
                int x;
                int y = c.y;

                while (y <= maxY)
                {
                    x = c.x + 1;
                    while (x <= maxX)
                    {
                        if (trees.ContainsKey((x, y)))
                        {
                            int dX = x - c.x;
                            int dY = y - c.y;
                            Coordinate2D cur = (x, y);
                            if (trees.ContainsKey(cur + (-dY, dX)) && trees.ContainsKey(c + (-dY, dX)))
                            {
                                if (dY == 0) p1++;
                                p2++;
                            }
                        }
                        x++;
                    }
                    y++;
                }
            }
        }

        protected override object SolvePartOne()
        {
            return p1;
        }

        protected override object SolvePartTwo()
        {
            return p2;
        }
    }
}
