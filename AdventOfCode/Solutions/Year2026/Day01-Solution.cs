using System;
using System.Text;
using System.Collections.Generic;
using AdventOfCode.UserClasses;
using System.Linq;
using System.Data;
using System.Threading;
using System.Security;
using static AdventOfCode.Solutions.Utilities;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(01, 2026, "")]
    class Day01 : ASolution
    {
        DefaultDictionary<int, int> IDs = new();

        public Day01() : base()
        {
            foreach(var n in Input.SplitByNewline())
            {
                IDs[int.Parse(n)]++;
            }
        }

        protected override object SolvePartOne()
        {
            var k = IDs.ToArray().OrderByDescending(b => b.Value).Take(3);
            return k.Aggregate(1, (a,b) => a * b.Key);
        }

        protected override object SolvePartTwo()
        {
            var k = IDs.ToArray().OrderBy(b => b.Value).Take(3);
            return k.Aggregate(1, (a, b) => a * b.Key);
        }
    }
}
