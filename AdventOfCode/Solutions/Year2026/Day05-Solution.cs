using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(05, 2026, "Rhythmic Factory")]
    class Day05 : ASolution
    {
        List<string> buttons = new();
        public Day05() : base()
        {
            foreach (var s in Input.Split())
            {
                buttons.Add(s.Trim('[', ']'));
            }
        }

        protected override object SolvePartOne()
        {
            HashSet<int> unique = new();

            List<List<string>> perms = new();

            for (int i = 0; i < buttons.Count; i++)
            {
                for (int j = 0; j < buttons.Count; j++)
                {
                    for (int k = 0; k < buttons.Count; k++)
                    {
                        perms.Add(new() { buttons[i], buttons[j], buttons[k] });
                    }
                    perms.Add(new() { buttons[i], buttons[j] });
                }
                perms.Add(new() { buttons[i] });
            }


            foreach (var perm in perms)
            {
                FancyMicrowave fm = new();
                foreach (var b in perm) fm.PressButton(b);
                unique.Add(fm.value);
            }

            return unique.Sum();
        }

        protected override object SolvePartTwo()
        {
            HashSet<int> seen = new();
            Queue<int> toTest = new();
            toTest.Enqueue(0);

            while (toTest.TryDequeue(out int cur))
            {
                if (!seen.Add(cur)) continue;
                foreach (var b in buttons)
                {
                    FancyMicrowave fm = new(cur);
                    fm.PressButton(b);
                    if (seen.Contains(fm.value) || fm.value > 9999) continue;
                    toTest.Enqueue(fm.value);
                }
            }

            return seen.Sum();
        }
    }

    internal class FancyMicrowave
    {
        private string v = "0";
        public int value => int.Parse(v);

        public FancyMicrowave() { }
        public FancyMicrowave(string v) { this.v = v; }
        public FancyMicrowave(int v) { this.v = v.ToString(); }

        public void PressButton(string button)
        {
            if (button == "bksp")
            {
                if (v.Length == 1) v = "0";
                else v = v[..^1];
            }
            else if (button == "oct")
            {
                v = Convert.ToString(value, 8);
            }
            else if (button[0] == '/')
            {
                v = (value / int.Parse(button.Substring(1))).ToString();
            }
            else if (button[0] == '*')
            {
                v = (value * int.Parse(button.Substring(1))).ToString();
            }
            else if (button.Contains("->"))
            {
                var t = button.Split("->");
                v = v.Replace(t[0], t[1]);
            }
            else
            {
                if (v == "0") v = button;
                else v = v + button;
            }
        }
    }
}
