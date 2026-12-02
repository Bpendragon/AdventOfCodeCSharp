using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(02, 2026, "Fulminating Farmland")]
    class Day02 : ASolution
    {
        Dictionary<(char, char), int> lut = new()
        {
            { ('r', 'r'), 6 },
            { ('r', 'o'), 1 },
            { ('r', 'y'), 2 },
            { ('r', 'g'), 3 },
            { ('r', 'b'), 4 },
            { ('r', 'v'), 5 },

            { ('o', 'r'), 5 },
            { ('o', 'o'), 6 },
            { ('o', 'y'), 1 },
            { ('o', 'g'), 2 },
            { ('o', 'b'), 3 },
            { ('o', 'v'), 4 },

            { ('y', 'r'), 4 },
            { ('y', 'o'), 5 },
            { ('y', 'y'), 6 },
            { ('y', 'g'), 1 },
            { ('y', 'b'), 2 },
            { ('y', 'v'), 3 },

            { ('g', 'r'), 3 },
            { ('g', 'o'), 4 },
            { ('g', 'y'), 5 },
            { ('g', 'g'), 6 },
            { ('g', 'b'), 1 },
            { ('g', 'v'), 2 },

            { ('b', 'r'), 2 },
            { ('b', 'o'), 3 },
            { ('b', 'y'), 4 },
            { ('b', 'g'), 5 },
            { ('b', 'b'), 6 },
            { ('b', 'v'), 1 },

            { ('v', 'r'), 1 },
            { ('v', 'o'), 2 },
            { ('v', 'y'), 3 },
            { ('v', 'g'), 4 },
            { ('v', 'b'), 5 },
            { ('v', 'v'), 6 },
        };

        DefaultDictionary<char, int> counts = new();

        public Day02() : base()
        {

        }

        protected override object SolvePartOne()
        {
            int sum = 0;
            char cur = 'r';

            foreach (char n in Input)
            {
                sum += lut[(cur, n)];
                counts[n]++;
                cur = n;
            }

            return sum;
        }

        protected override object SolvePartTwo()
        {
            return counts.Sum(a => a.Value * 6) - 5;
        }
    }
}
