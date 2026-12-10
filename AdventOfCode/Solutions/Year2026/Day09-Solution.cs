using AdventOfCode.UserClasses.DataStructures;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using static AdventOfCode.Solutions.Utilities;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(09, 2026, "Peaceful Parlor")]
    class Day09 : ASolution
    {
        Dictionary<Coordinate2D, char> damagedBoard;
        int maxX;
        int maxY;

        Dictionary<char, int> costs = new()
        {
            {'.', 0 },
            {'#', 0 },
            {'|', 2 },
            {'-', 3 },
            {'F', 5 },
            {'7', 7 },
            {'L', 11 },
            {'J', 13 }
        };

        Dictionary<char, HashSet<CompassDirection>> joints = new() {
            {'.', new() { N, S, E, W} },
            {'#', new() { } },
            {'|', new() { N, S } },
            {'-', new() { E, W } },
            {'F', new() { S, E } },
            {'7', new() { S, W } },
            {'L', new() { N, E } },
            {'J', new() { N, W } }
        };

        List<char> trace = new() { '-', '|', 'F', '7', 'L', 'J' };

        DisjointSet<Coordinate2D> traces = new();


        public Day09() : base()
        {
            (damagedBoard, maxX, maxY) = Input.GenerateMap(discardDot: false);
            foreach (var kvp in damagedBoard)
            {
                traces.MakeSet(kvp.Key);
            }

            foreach (var kvp in damagedBoard.Where(a => a.Value != '.')) // prejoin existing traces to their known neighbors
            {
                foreach (var dir in joints[kvp.Value])
                {
                    var neighbor = damagedBoard.GetDirection(kvp.Key, dir, defaultVal: '#', flipY: true);
                    if (joints[neighbor].Contains(dir.Flip())) traces.Union(kvp.Key, kvp.Key.Move(dir, true));
                }

            }

        }

        protected override object SolvePartOne()
        {

            Solve();
            return PrintCost(damagedBoard);
        }

        protected override object SolvePartTwo()
        {
            Solve(true);
            return PrintCost(damagedBoard); ;
        }

        private long PrintCost(Dictionary<Coordinate2D, char> board) => board.Sum(kvp => (1 + kvp.Key.y + (1000L * kvp.Key.x)) * costs[kvp.Value]);

        private void Solve(bool oneLoop = false)
        {
            int tracesRemaining = damagedBoard.Count(a => a.Value == '.');
            int tracesAtLoopStart;
            do
            {
                tracesAtLoopStart = tracesRemaining;
                Dictionary<Coordinate2D, char> tmp = new(damagedBoard);

                foreach (var loc in damagedBoard.Where(a => a.Value == '.').Select(a => a.Key))
                {

                    List<(CompassDirection dir, char v)> posConns = new();

                    foreach (CompassDirection dir in Cardinals)
                    {
                        var t = tmp.GetDirection(loc, dir, defaultVal: '#', flipY: true);

                        if (joints[t].Contains(dir.Flip()))
                        {
                            posConns.Add((dir, t));
                        }
                    }

                    if (posConns.Count == 2) //Easy guaranteed connection
                    {
                        (var fDir, var sDir) = (posConns[0].dir, posConns[1].dir);

                        char next = joints.Where(a => a.Key != '.' && a.Value.Contains(fDir) && a.Value.Contains(sDir)).First().Key;

                        tmp[loc] = next;

                        foreach (var dir in joints[next]) traces.Union(loc, loc.Move(dir, true));
                        tracesRemaining--;
                        continue;
                    }
                    else if (posConns.Count(a => a.v != '.') == 2) //Connection forced by two bare ends that need joined
                    {
                        (var fDir, var sDir) = (posConns.First(a => a.v != '.').dir, posConns.Last(a => a.v != '.').dir);

                        char next = joints.Where(a => a.Key != '.' && a.Value.Contains(fDir) && a.Value.Contains(sDir)).First().Key;

                        tmp[loc] = next;

                        foreach (var dir in joints[next]) traces.Union(loc, loc.Move(dir, true));
                        tracesRemaining--;
                        continue;
                    }
                    
                    if (oneLoop
                        && posConns.Count > 2
                        && posConns.Count(a => traces.IsSameSet(loc, loc.Move(a.dir, true))) > 1) //Remove items from possConnections that would form a loop, you are allowed 1 because bare ends add their next member to their sets.
                    {
                        posConns.RemoveAll(a => traces.IsSameSet(loc, loc.Move(a.dir, true)) && a.v == '.');

                        if (posConns.Count == 2) //Easy guaranteed connection
                        {
                            (var fDir, var sDir) = (posConns[0].dir, posConns[1].dir);

                            char next = joints.Where(a => a.Key != '.' && a.Value.Contains(fDir) && a.Value.Contains(sDir)).First().Key;

                            tmp[loc] = next;

                            foreach (var dir in joints[next]) traces.Union(loc, loc.Move(dir, true));
                            tracesRemaining--;
                        }
                        else if (posConns.Count(a => a.v != '.') == 2) //Connection forced by two bare ends that need joined
                        {
                            (var fDir, var sDir) = (posConns.First(a => a.v != '.').dir, posConns.Last(a => a.v != '.').dir);

                            char next = joints.Where(a => a.Key != '.' && a.Value.Contains(fDir) && a.Value.Contains(sDir)).First().Key;

                            tmp[loc] = next;

                            foreach (var dir in joints[next]) traces.Union(loc, loc.Move(dir, true));
                            tracesRemaining--;
                        }
                    }
                }
                damagedBoard = tmp;
            } while (tracesRemaining > 0 && tracesAtLoopStart > tracesRemaining);
        }
    }
}
