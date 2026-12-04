using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(04, 2026, "Perilous Pier")]
    class Day04 : ASolution
    {
        List<string> barcodes;
        public Day04() : base()
        {
            barcodes = Input.SplitByNewline();
        }

        protected override object SolvePartOne()
        {
            int res = 0;

            foreach (var b in barcodes) res += FindShortest(b);

            return res;
        }

        protected override object SolvePartTwo()
        {
            return FindShortest(barcodes.JoinAsStrings());
        }

        private int FindShortest(string b)
        {
            int count = 0;
            var t = b.Trim('?'); //Leading and trailing ? are irrelevant
            if (t.Distinct().Count() == 1 || string.IsNullOrWhiteSpace(t) ||
                (t.Distinct().Count() == 2 && t.Distinct().Any(c => c == '?'))) count++; //Same character repeating (possibly with interspersed ?) or all ? (trimmed to "")
            else
            {
                int i;
                bool found = false;
                for (i = 1; i <= t.Count() && !found; i++)
                {
                    var c = t.StringChunks(i).ToList();
                    if (c.Count() == 1) break;
                    if (c[^1].Length != i)
                    {
                        c[^1] = c[^1].PadRight(i, '?');
                    }

                    bool cont = true;
                    for (int j = 0; j < i && cont; j++)
                    {
                        char n = '?';
                        foreach (var s in c)
                        {
                            if (s[j] == '?') continue;
                            else if (n == '?') n = s[j];
                            else if (n == s[j]) continue;
                            else
                            {
                                cont = false;
                                break;
                            }
                        }
                    }
                    found = cont;
                }
                count += i;
                if (found) count--;

            }
            return count;
        }
    }
}
