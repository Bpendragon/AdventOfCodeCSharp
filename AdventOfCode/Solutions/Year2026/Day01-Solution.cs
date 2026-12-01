using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(01, 2026, "Dusty Shed")]
    class Day01 : ASolution
    {

        IEnumerable<KeyValuePair<int, int>> sorted;
        public Day01() : base()
        {
            DefaultDictionary<int, int> IDs = new();

            foreach (var n in Input.SplitByNewline())
            {
                IDs[int.Parse(n)]++;
            }
            sorted = IDs.ToArray().OrderBy(b => b.Value);
        }

        protected override object SolvePartOne()
        {
            return sorted.TakeLast(3).Aggregate(1, (a,b) => a * b.Key);
        }

        protected override object SolvePartTwo()
        {
            return sorted.Take(3).Aggregate(1, (a, b) => a * b.Key);
        }
    }
}
