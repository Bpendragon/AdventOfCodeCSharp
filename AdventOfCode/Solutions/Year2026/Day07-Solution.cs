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
        public Day07() : base()
        {
            instructions = Input.SplitByNewline();
            toComplete = instructions.ToHashSet<string>();


        }

        protected override object SolvePartOne()
        {
            int stepsRemoved;
            do
            {
                stepsRemoved = 0;
                foreach (var i in toComplete.ToList())
                {
                    var parts = i.Split();

                    string p1 = parts[0];
                    if (parts[2] == "at")
                    {
                        var loc = new Coordinate2D(parts[^1]);
                        map[p1] = loc;
                        toComplete.Remove(i);
                        stepsRemoved++;
                    }
                    else if (parts[2] == "between")
                    {
                        var p2 = parts[3];
                        var p3 = parts[5];

                        if (map.ContainsKey(p2) && map.ContainsKey(p3))
                        {
                            map[p1] = map[p2].MidPoint(map[p3]);
                            toComplete.Remove(i);
                            stepsRemoved++;
                        }
                    }
                    else
                    {
                        var p2 = parts[^1];
                        if (map.ContainsKey(p2))
                        {
                            map[p1] = map[p2] + new Coordinate2D(parts[2]);
                            toComplete.Remove(i);
                            stepsRemoved++;
                        }
                    }
                }
            } while (stepsRemoved > 0);

            return map["SHOVEL"];
        }

        protected override object SolvePartTwo()
        {
            //Build System of Linear Equations, we can use the bit from part 1 as easy wins which may help speed up part 2
            //First collect all points, start with the known ones. 
            Dictionary<string, int> points = new(); //value is the index.
            List<LinEquation> equations = new();
            var keys = map.KeyList();
            int index = 2;
            points["SHOVEL"] = 0;
            points["X"] = 1;
            foreach (var p in keys)
            {
                LinEquation ln = new();
                if (!points.ContainsKey(p))
                {
                    points[p] = index;
                    index++;
                }
                ln.coef[p] = 1.0;
                ln.result = new(map[p].x, map[p].y);
                equations.Add(ln);

            }

            foreach (var i in toComplete.ToList())
            {
                var parts = i.Split();

                string p1 = parts[0];
                string p2;
                string p3;
                Complex n;

                if (parts[2] == "between")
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
                    A[i,points[c.Key]] = c.Value;
                }
            }

            Matrix<Complex> Ap = Matrix<Complex>.Build.DenseOfArray(A);

            var AI = Ap.PseudoInverse();

            Matrix<Complex> bV = Matrix<Complex>.Build.Dense(b.Length, 1);

            for (int i = 0; i < b.Length; i++) bV[i, 0] = b[i];

            var x = AI * bV;

            var res = new Coordinate2D(x[1, 0]);

            return $"{res.x},{res.y}";
        }

        internal class LinEquation
        {
            public Dictionary<string, double> coef { get; set; } = new();
            public Complex result { get; set; }
        }

        private void rref(Complex[][] A, int rows, int columns, double epsilon = 1e-9)
        {
            int lead = 0;
            for(int r = 0; r < rows; r++)
            {
                if (lead >= columns) break;
                int i = r;
                while (A[i][lead].Real == 0)
                {
                    i++;
                    if(i == rows)
                    {
                        i = r;
                        lead++;
                        if(lead == columns)
                        {
                            lead--;
                            break;
                        }
                    }
                }

                var tmp = A[r];
                A[i] = A[r];
                A[r] = tmp;

                var div = A[r][lead].Real;
                if(div != 0)
                {
                    for(int j = 0; j < columns; j++)
                    {
                        A[r][j] /= div;
                        if (A[r][j].Real < epsilon) A[r][j] = new(0, A[r][j].Imaginary);
                        if (A[r][j].Imaginary < epsilon) A[r][j] = new(A[r][j].Real, 0);
                    }
                }
                for(int j = 0; j < rows; j++)
                {
                    if(j != r)
                    {
                        var sub = A[j][lead];
                        for (int k = 0; k < columns; k++) A[j][k] -= (sub * A[r][k]);
                    }
                }
                lead++;
            }
        }

    }
}
