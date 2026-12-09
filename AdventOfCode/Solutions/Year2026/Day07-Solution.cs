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
using System.Numerics;
using MathNet.Numerics.LinearAlgebra;



namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(07, 2026, "Lava Flows")]
    class Day07 : ASolution
    {
        List<string> instructions = new();
        Dictionary<string, Coordinate2D> map = new();
        HashSet<string> toComplete = new();
        Dictionary<string, int> points = new(); //value is the index.

        Matrix<Complex> result;

        public Day07() : base()
        {
            instructions = Input.SplitByNewline();
            toComplete = instructions.ToHashSet<string>();

            
            List<LinEquation> equations = new();
            int index = 2;
            points["SHOVEL"] = 0;
            points["X"] = 1;

            foreach (var i in instructions)
            {
                var parts = i.Split();

                string p1 = parts[0];
                string p2;
                string p3;
                Complex n;

                if (parts[2] == "at")
                {
                    if (!points.ContainsKey(p1))
                    {
                        points[p1] = index;
                        index++;
                    }
                    var loc = new Coordinate2D(parts[^1]);
                    n = new(loc.x, loc.y);
                    LinEquation ln = new();
                    ln.coef[p1] = 1;
                    ln.result = n;
                    equations.Add(ln);
                }
                else if (parts[2] == "between")
                {
                    p2 = parts[3];
                    p3 = parts[5];
                    n = new(0, 0);

                    if (!points.ContainsKey(p1))
                    {
                        points[p1] = index;
                        index++;
                    }
                    if (!points.ContainsKey(p2))
                    {
                        points[p2] = index;
                        index++;
                    }
                    if (!points.ContainsKey(p3))
                    {
                        points[p3] = index;
                        index++;
                    }

                    LinEquation ln = new();
                    ln.result = n;
                    ln.coef[p1] = 1;
                    ln.coef[p2] = -0.5;
                    ln.coef[p3] = -0.5;

                    equations.Add(ln);
                }
                else
                {
                    p2 = parts[^1];

                    if (!points.ContainsKey(p1))
                    {
                        points[p1] = index;
                        index++;
                    }
                    if (!points.ContainsKey(p2))
                    {
                        points[p2] = index;
                        index++;
                    }

                    Coordinate2D delta = new(parts[2]);
                    n = new(delta.x, delta.y);
                    LinEquation ln = new();
                    ln.result = n;
                    ln.coef[p1] = 1;
                    ln.coef[p2] = -1;

                    equations.Add(ln);
                }
            }
            Complex[,] A = new Complex[equations.Count, points.Count];
            Complex[] b = new Complex[equations.Count];

            for (int i = 0; i < equations.Count; i++)
            {
                var ln = equations[i];
                b[i] = ln.result;

                foreach (var c in ln.coef)
                {
                    A[i, points[c.Key]] = c.Value;
                }
            }

            Matrix<Complex> Ap = Matrix<Complex>.Build.DenseOfArray(A);

            var AI = Ap.PseudoInverse();

            Matrix<Complex> bV = Matrix<Complex>.Build.Dense(b.Length, 1);

            for (int i = 0; i < b.Length; i++) bV[i, 0] = b[i];

            result = AI * bV;
        }

        protected override object SolvePartOne()
        {
            Coordinate2D res = new(result[points["SHOVEL"], 0]);
            return $"{res.x},{res.y}";
        }

        protected override object SolvePartTwo()
        {
            Coordinate2D res = new(result[points["X"], 0]);
            return $"{res.x},{res.y}";
        }

        internal class LinEquation
        {
            public Dictionary<string, double> coef { get; set; } = new();
            public Complex result { get; set; }
        }
    }
}
