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
    [DayInfo(08, 2026, "")]
    class Day08 : ASolution
    {
        string seed;
        int start;
        int length;
        public Day08() : base()
        {
            var lines = Input.SplitByNewline();
            seed = lines[0].Split()[^1];
            start = int.Parse(lines[1].Split()[^1]);
            length = int.Parse(lines[2].Split()[^1]);
        }

        protected override object SolvePartOne()
        {
            StringBuilder sb = new();

            for (int i = -1; i < length - 1; i++)
            {
                sb.Append(charAt(start + i));
            }

            return sb.ToString();
        }

        protected override object SolvePartTwo()
        {
            long newStart = start + 100_000_000_000_000;

            StringBuilder sb = new();

            for(int i = -1; i < length - 1; i++)
            {
                sb.Append(charAt(newStart + i));
            }

            return sb.ToString();
        }

        char charAt(long i)
        {
            while(i >= seed.Length)
            {
                var x = i - seed.Length; //remove offset caused by seed length
                long j = ((long)(Math.Sqrt(8 * x + 1) + 1)) / 2; //Inverse triangle number to find which step added the char. This is also the length of the string added in that step
                var offset = x - (j * (j - 1)) / 2; //If x was added in step J that means that it is at tri(j-1) + offset
                i = 2 * j - 2 - offset; //The values are reversed, so we step back from where we started to the point that we pulled from.
            }

            return seed[(int)i];
        }


    }
}
