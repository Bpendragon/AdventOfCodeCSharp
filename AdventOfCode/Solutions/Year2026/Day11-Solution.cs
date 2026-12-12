using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AdventOfCode.Solutions.Year2026
{
    [DayInfo(11, 2026, "Sprawling Warehouse")]
    class Day11 : ASolution
    {
        List<Instruction> instructions = new();
        public Day11() : base()
        {
            instructions = Input.SplitByNewline().Select(a => new Instruction(a)).ToList();
        }

        protected override object SolvePartOne()
        {
            long acc = 2026;
            long tmp = 0;
            foreach (var ins in instructions)
            {
                switch (ins.Action)
                {
                    case Add:
                        tmp = acc + ins.Value;
                        break;
                    case Sub:
                        tmp = ins.Value - acc;
                        break;
                }

                switch (ins.Condition)
                {
                    case None:
                        acc = tmp;
                        break;
                    case Greater:
                        acc = acc > ins.ConVal ? tmp : acc;
                        break;
                    case Less:
                        acc = acc < ins.ConVal ? tmp : acc;
                        break;
                }
            }
            return acc;
        }

        protected override object SolvePartTwo()
        {
            instructions.Reverse();
            MultiRange res = new();
            res.Add(new(2026, 2027));

            foreach (var ins in instructions)
            {
                MultiRange newRanges = new();

                for (int i = 0; i < res.Ranges.Count; i++)
                {
                    var oldRange = res.Ranges[i];
                    MyRange tmp = ins.Action switch
                    {
                        Add => new(oldRange.Start - ins.Value, oldRange.End - ins.Value),
                        Sub => new(ins.Value - oldRange.End + 1, ins.Value - oldRange.Start + 1),
                        _ => throw new ArgumentOutOfRangeException()
                    };

                    if (ins.Condition == None) newRanges.Add(tmp);
                    else
                    {
                        switch (ins.Condition)
                        {
                            case Greater:
                                tmp = new(Math.Max(tmp.Start, ins.ConVal + 1), tmp.End);
                                oldRange = new(oldRange.Start, Math.Min(oldRange.End, ins.ConVal + 1));
                                break;
                            case Less:
                                tmp = new(tmp.Start, Math.Min(tmp.End, ins.ConVal));
                                oldRange = new(Math.Max(oldRange.Start, ins.ConVal), oldRange.End);
                                break;
                        }
                        if (tmp.Len > 0) newRanges.Add(tmp);
                        if (oldRange.Len > 0) newRanges.Add(oldRange);

                    }
                }

                newRanges.Merge();
                res = newRanges;
            }

            return res.len;
        }

        private struct Instruction
        {
            public long Value { get; }
            public long ConVal { get; } = -1;
            public InstructionType Action { get; }
            public ConditionType Condition { get; }

            public Instruction(string l)
            {
                var parts = l.Split();

                switch (parts[3])
                {
                    case "+":
                        Value = long.Parse(parts[4]);
                        Action = InstructionType.Add;
                        break;
                    case "-":
                        Value = long.Parse(parts[2]);
                        Action = InstructionType.Sub;
                        break;
                }

                if (parts.Length == 9)
                {
                    ConVal = long.Parse(parts[^1]);
                    switch (parts[7])
                    {
                        case ">":
                            Condition = ConditionType.Greater;
                            break;
                        case "<":
                            Condition = ConditionType.Less;
                            break;
                    }
                }
                else Condition = ConditionType.None;
            }
        }

        private enum InstructionType
        {
            Add,
            Sub
        }

        private enum ConditionType
        {
            None,
            Greater,
            Less
        }

        const InstructionType Add = InstructionType.Add;
        const InstructionType Sub = InstructionType.Sub;

        const ConditionType None = ConditionType.None;
        const ConditionType Greater = ConditionType.Greater;
        const ConditionType Less = ConditionType.Less;
    }
}
