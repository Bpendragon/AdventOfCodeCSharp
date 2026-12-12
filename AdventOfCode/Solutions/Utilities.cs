/**
 * This utility class is largely based on:
 * https://github.com/jeroenheijmans/advent-of-code-2018/blob/master/AdventOfCode2018/Util.cs
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

using static System.Runtime.InteropServices.JavaScript.JSType;


namespace AdventOfCode.Solutions
{

    public static class Utilities
    {
        private const CompassDirection N = CompassDirection.N;
        private const CompassDirection S = CompassDirection.S;
        private const CompassDirection E = CompassDirection.E;
        private const CompassDirection W = CompassDirection.W;
        private const CompassDirection NE = CompassDirection.NE;
        private const CompassDirection NW = CompassDirection.NW;
        private const CompassDirection SE = CompassDirection.SE;
        private const CompassDirection SW = CompassDirection.SW;

        public static CompassDirection Flip(this CompassDirection dir)
        {
            return (dir) switch
            {
                N => S,
                S => N,
                E => W,
                W => E,
                NE => SW,
                SW => NE,
                SE => NW,
                NW => SE,
                _ => throw new ArgumentException()
            };
        }

        public static readonly List<CompassDirection> Cardinals = new() { N, E, S, W };

        /// <summary>
        /// Turns a string into a list of int. 
        /// </summary>
        /// <param name="str">The string to split up</param>
        /// <param name="delimiter">How to split. Default is each character becomes an int.</param>
        /// <returns>A list of integers</returns>
        public static List<int> ToIntList(this string str, string delimiter = "")
        {
            if (delimiter == "")
            {
                List<int> result = new();
                foreach (char c in str) if (int.TryParse(c.ToString(), out int n)) result.Add(n);
                return result;
            }
            else
            {
                return str
                    .Split(delimiter)
                    .Where(n => int.TryParse(n, out int v))
                    .Select(n => Convert.ToInt32(n))
                    .ToList();
            }
        }

        /// <summary>
        /// Extract all the positive integers from a string, automatically delimits on all non numeric chars
        /// </summary>
        /// <param name="str">String to search</param>
        /// <returns>An ordered enumerable of the integers found in the string.</returns>
        public static IEnumerable<int> ExtractPosInts(this string str)
        {
            return Regex.Matches(str, "\\d+").Select(m => int.Parse(m.Value));
        }

        /// <summary>
        /// Extracts all int from a string, treats `-` as a negative sign.
        /// </summary>
        /// <param name="str">String to search</param>
        /// <returns>An ordered enumerable of the integers found in the string.</returns>
        public static IEnumerable<int> ExtractInts(this string str)
        {
            return Regex.Matches(str, "-?\\d+").Select(m => int.Parse(m.Value));
        }

        /// <summary>
        /// Extracts all ints from a string, treats `-` as a negative sign.
        /// </summary>
        /// <param name="str">String to search</param>
        /// <returns>An ordered enumerable of the integers found in the string.</returns>
        public static IEnumerable<long> ExtractLongs(this string str)
        {
            return Regex.Matches(str, "-?\\d+").Select(m => long.Parse(m.Value));
        }

        /// <summary>
        /// Extract all the positive integers from a string, automatically deliminates on all non numeric chars
        /// </summary>
        /// <param name="str">String to search</param>
        /// <returns>An ordered enumerable of the integers found in the string.</returns>
        public static IEnumerable<long> ExtractPosLongs(this string str)
        {
            return Regex.Matches(str, "\\d+").Select(m => long.Parse(m.Value));
        }

        /// <summary>
        /// Extracts all "Words" (including xnoppyt) from a string
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static IEnumerable<string> ExtractWords(this string str)
        {
            return Regex.Matches(str, "[a-zA-z]+").Select(a => a.Value);
        }

        // Because trhe Built-in Chunk function returns char[] instead of string.
        public static IEnumerable<string> StringChunks(this string str, int maxChunkSize)
        {
            for (int i = 0; i < str.Length; i += maxChunkSize)
                yield return str.Substring(i, Math.Min(maxChunkSize, str.Length - i));
        }

        public static List<long> ToLongList(this string str, string delimiter = "")
        {
            if (delimiter == "")
            {
                List<long> result = new();
                foreach (char c in str) if (long.TryParse(c.ToString(), out long n)) result.Add(n);
                return result.ToList();
            }
            else
            {
                return str
                    .Split(delimiter)
                    .Where(n => long.TryParse(n, out long v))
                    .Select(n => Convert.ToInt64(n))
                    .ToList();
            }

        }

        public static int[] ToIntArray(this string[] array)
        {
            return string.Join(",", array).ToIntList(",").ToArray();
        }

        public static void WriteLine(object str)
        {
            Console.WriteLine(str);
            Trace.WriteLine(str);
        }
        public static void Write(object str)
        {
            Console.Write(str);
            Trace.Write(str);
        }

        public static string Repeat(this string text, int n, string seperator = "")
        {
            return new StringBuilder((text.Length + seperator.Length) * n)
              .Insert(0, $"{text}{seperator}", n)
              .ToString();
        }

        public static int MinOfMany(params int[] items)
        {
            int result = items[0];
            for (int i = 1; i < items.Length; i++)
            {
                result = Math.Min(result, items[i]);
            }
            return result;
        }

        public static int MaxOfMany(params int[] items)
        {
            int result = items[0];
            for (int i = 1; i < items.Length; i++)
            {
                result = Math.Max(result, items[i]);
            }
            return result;
        }

        // https://stackoverflow.com/a/3150821/419956 by @RonWarholic
        public static IEnumerable<T> Flatten<T>(this T[,] map)
        {
            for (int row = 0; row < map.GetLength(0); row++)
            {
                for (int col = 0; col < map.GetLength(1); col++)
                {
                    yield return map[row, col];
                }
            }
        }

        public static IEnumerable<long> LongRange(long start, long count)
        {
            var end = start + count;
            for (var current = start; current < end; ++current)
            {
                yield return current;
            }
        }

        public static string JoinAsStrings<T>(this IEnumerable<T> items)
        {
            return string.Join("", items);
        }

        public static string JoinAsStrings<T>(this IEnumerable<T> items, char seperator)
        {
            return string.Join(seperator, items);
        }

        public static string JoinAsStrings<T>(this IEnumerable<T> items, string seperator)
        {
            return string.Join(seperator, items);
        }

        /// <summary>
        /// Converts an int to a binary string, left padded to a given length 
        /// </summary>
        /// <param name="n">int to convert.</param>
        /// <param name="bits">Total number of bits.</param>
        /// <returns>String representation</returns>
        /// <example>
        /// Shows how padding works.
        /// <code>
        ///     2.ToBinaryString(4)
        ///     > 0011 #The binary Value of 2 is 10, left padded to 4 digits
        /// </code>
        /// </example>
        public static string ToBinaryString(this int n, int bits = 32)
        {
            return Convert.ToString(n, 2).PadLeft(bits, '0');
        }

        public static List<string> SplitByNewline(this string input, bool blankLines = false, bool shouldTrim = true)
        {
            return input
               .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
               .Where(s => blankLines || !string.IsNullOrWhiteSpace(s))
               .Select(s => shouldTrim ? s.Trim() : s)
               .ToList();
        }

        public static List<string> SplitByDoubleNewline(this string input, bool blankLines = false, bool shouldTrim = true)
        {
            return input
               .Split(new[] { "\r\n\r\n", "\r\r", "\n\n" }, StringSplitOptions.None)
               .Where(s => blankLines || !string.IsNullOrWhiteSpace(s))
               .Select(s => shouldTrim ? s.Trim() : s)
               .ToList();
        }

        /// <summary>
        /// Splits the input into columns, this is sometimes nice for maps drawing. 
        /// Automatically expands to a full rectangle iff needed based on max length and number of rows. 
        /// Empty cells are denoted as ' ' (Space character)
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string[] SplitIntoColumns(this string input)
        {
            var rows = input.SplitByNewline(false, false);
            int numColumns = rows.Max(x => x.Length);

            var res = new string[numColumns];
            for (int i = 0; i < numColumns; i++)
            {
                StringBuilder sb = new();
                foreach (var row in rows)
                {
                    try
                    {
                        sb.Append(row[i]);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        sb.Append(' ');
                    }
                }
                res[i] = sb.ToString();
            }
            return res;
        }

        public static List<T> AlongDiagonals<T>(this Dictionary<Coordinate2D, T> input, Coordinate2D start, CompassDirection direction)
        {

            throw new NotImplementedException();
        }

        //Removes a specified row AND column from a multidimensional array.
        public static int[,] TrimArray(this int[,] originalArray, int rowToRemove, int columnToRemove)
        {
            int[,] result = new int[originalArray.GetLength(0) - 1, originalArray.GetLength(1) - 1];

            for (int i = 0, j = 0; i < originalArray.GetLength(0); i++)
            {
                if (i == rowToRemove)
                    continue;

                for (int k = 0, u = 0; k < originalArray.GetLength(1); k++)
                {
                    if (k == columnToRemove)
                        continue;

                    result[j, u] = originalArray[i, k];
                    u++;
                }
                j++;
            }

            return result;
        }

        public static IEnumerable<IEnumerable<T>> SlidingWindow<T>(this IEnumerable<T> source, int windowSize)
        {
            if(windowSize == source.Count())
            {
                yield return source;
                yield break;
            }
            if (windowSize > source.Count())
                throw new ArgumentException("Window Size must be less than input count");
            Queue<T> q = new(windowSize);
            int i;
            for(i = 0; i < windowSize; i++)
            {
                q.Enqueue(source.ElementAt(i));
            }
            yield return q.ToArray();

            while(i < source.Count())
            {
                q.Dequeue();
                q.Enqueue(source.ElementAt(i));
                yield return q.ToArray();
                i++;
            }
        }

        public static string Reverse(this string str)
        {
            char[] arr = str.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        public static int ManhattanDistance(this (int x, int y) a, (int x, int y) b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
        }

        public static int ManhattanDistance(this (int x, int y, int z) a, (int x, int y, int z) b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y) + Math.Abs(a.z - b.z);
        }

        public static long ManhattanDistance(this (long x, long y) a, (long x, long y) b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
        }

        public static long ManhattanDistance(this (long x, long y, long z) a, (long x, long y, long z) b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y) + Math.Abs(a.z - b.z);
        }

        public static long ManhattanMagnitude(this (long x, long y, long z) a) => a.ManhattanDistance((0, 0, 0));

        public static double FindGCD(double a, double b)
        {
            if (a == 0 || b == 0) return Math.Max(a, b);
            return (a % b == 0) ? b : FindGCD(b, a % b);
        }

        public static double FindLCM(double a, double b) => a * b / FindGCD(a, b);

        public static long FindGCD(long a, long b)
        {
            if (a == 0 || b == 0) return Math.Max(a, b);
            return (a % b == 0) ? b : FindGCD(b, a % b);
        }

        public static long FindLCM(long a, long b) => a * b / FindGCD(a, b);

        public static void Repeat(this Action action, int count)
        {
            for (int i = 0; i < count; i++) action();
        }

        public static long ChineseRemainderTheorem(IEnumerable<long> periods, IEnumerable<long> remainders)
        {
            if (periods.Count() != remainders.Count()) throw new ArgumentException("Lists must be the same length");
            var z = periods.Zip(remainders);

            (long period, long remainder) curVal = z.First();

            foreach (var congruence in z.Skip(1))
            {
                curVal = CombinedPeriodAndRemainder(curVal, congruence);
            }

            return Mod(curVal.remainder, curVal.period);

        }

        //Gets a combined period and remainder for two numbers and their remainders. This is about half a step from finding the solution to a set of 2 congruences (i.e. Chinese Remainder Theorem)
        public static (long period, long remainder) CombinedPeriodAndRemainder(long periodA, long remainderA, long periodB, long remainderB)
        {
            (var gcd, var s, var t) = ExtendedGCD(periodA, periodB);
            long remainderDelta = remainderA - remainderB;
            (var pdQ, var pdR) = DivMod(remainderDelta, gcd);
            if (pdR != 0) throw new Exception($"Will never align, {periodA} and {periodB} must not be coprime");

            long combinedPeriod = (periodA / gcd) * periodB;
            long combinedRemainder;
            try
            {
                combinedRemainder = Mod((remainderA - (s * pdQ * periodA)), combinedPeriod);
            }
            catch (OverflowException)
            {
                BigInteger bi = s;
                bi = bi * pdQ;
                bi = bi * periodA;
                bi = remainderA - bi;
                bi = bi % combinedPeriod;
                bi = bi < 0 ? bi + combinedPeriod : bi;
                combinedRemainder = long.Parse(bi.ToString());
            }

            return (combinedPeriod, combinedRemainder);
        }

        public static (long period, long remainder) CombinedPeriodAndRemainder((long period, long remainder) A, (long period, long remainder) B) => CombinedPeriodAndRemainder(A.period, A.remainder, B.period, B.remainder);

        public static (long q, long r) DivMod(long a, long b) => (a / b, a % b);

        public static (long gcd, long x, long y) ExtendedGCD(long a, long b)
        {
            long oldR = a;
            long r = b;
            long oldS = 1;
            long s = 0;
            long oldT = 0;
            long t = 1;

            while (r != 0)
            {
                (var q, var rem) = DivMod(oldR, r);
                oldR = r;
                r = rem;

                var tmp = s;
                s = oldS - (q * s);
                oldS = tmp;

                tmp = t;
                t = oldT - (q * t);
                oldT = tmp;
            }

            return (oldR, oldS, oldT);
        }

        public static int Mod(int x, int m)
        {
            int r = x % m;
            return r < 0 ? r + m : r;
        }

        public static long Mod(long x, long m)
        {
            long r = x % m;
            return r < 0 ? r + m : r;
        }


        //Fermat was a Genius
        public static long ModInverse(long a, long n)
        {
            return ModPower(a, n - 2, n);
        }

        public static long ModPower(long x, long y, long p)
        {
            return (long)BigInteger.ModPow(x, y, p);
        }

        //An actually useful algorithm because it allows for the same item to appear multiple times in the source list. See 2024 Day 21 for why that might be needed. 
        public static IEnumerable<IEnumerable<T>> Permutations<T>(this IEnumerable<T> values)
        {
            var valList = values.ToArray();
            T[] current = new T[values.Count()];
            yield return (T[])valList.Clone();

            int[] indices = Enumerable.Range(0, valList.Length).ToArray();

            int j, k;

            while (true)
            {
                for (j = valList.Length - 2; j >= 0; j--)
                    if (indices[j + 1] > indices[j]) break;

                if (j == -1) yield break;

                for (k = valList.Length - 1; k > j; k--)
                    if (indices[k] > indices[j]) break;

                int temp = indices[j];
                indices[j] = indices[k];
                indices[k] = temp;

                for (int i = j + 1; i < indices.Length; i++)
                {
                    if (i > indices.Length - i + j) break;
                    temp = indices[i];
                    indices[i] = indices[indices.Length - i + j];
                    indices[indices.Length - i + j] = temp;
                }

                for (int i = 0; i < valList.Length; i++)
                    current[i] = valList[indices[i]];

                yield return (T[])current.Clone();
            }

        }

        public static IEnumerable<IEnumerable<T>> Permutations<T>(this IEnumerable<T> values, int subcount)
        {
            var comboList = values.Combinations(subcount).ToList();
            foreach (IEnumerable<T> combination in comboList)
            {
                IEnumerable<IEnumerable<T>> perms = Permutations(combination);
                foreach (int i in Enumerable.Range(0, perms.Count())) yield return perms.ElementAt(i);
            }
        }

        public static IEnumerable<(TFirst First, TSecond Second)> Combinations<TFirst, TSecond>(this IEnumerable<TFirst> values, IEnumerable<TSecond> other)
        {
            foreach(var f in values)
            {
                foreach(var s in other)
                {
                    yield return (f, s);
                }
            }
        }

        // Enumerate all possible m-size combinations of [0, 1, ..., n-1] array
        // in lexicographic order (first [0, 1, 2, ..., m-1]).
        private static IEnumerable<int[]> Combinations(int m, int n)
        {
            int[] result = new int[m];

            Stack<int> stack = new(m);
            stack.Push(0);
            while (stack.Count > 0)
            {
                int index = stack.Count - 1;
                int value = stack.Pop();
                while (value < n)
                {
                    result[index++] = value++;
                    stack.Push(value);
                    if (index != m) continue;
                    yield return (int[])result.Clone();
                    break;
                }
            }
        }

        public static IEnumerable<IEnumerable<T>> Combinations<T>(this IEnumerable<T> array, int m)
        {
            if (array.Count() < m)
                throw new ArgumentException("Array length can't be less than number of selected elements");
            if (m < 1)
                throw new ArgumentException("Number of selected elements can't be less than 1");

            T[] result = new T[m];
            if (m == 1)
            {
                foreach(T a in array)
                {
                    result[0] = a;
                    yield return (IEnumerable<T>)result.Clone();
                }
                yield break;
            }
            if (m == 2) //Short Circuit to much faster method
            {
                foreach (var p in array.Pairs())
                {
                    result[0] = p.Item1;
                    result[1] = p.Item2;
                    yield return (IEnumerable<T>)result.Clone();
                }
                yield break;
            }

            foreach (int[] j in Combinations(m, array.Count()))
            {
                for (int i = 0; i < m; i++)
                {
                    result[i] = array.ElementAt(j[i]);
                }
                yield return (IEnumerable<T>)result.Clone();
            }
        }

        public static IEnumerable<(T, T)> Pairs<T>(this IEnumerable<T> array)
        {
            var t = array.ToList();
            if (array.Count() < 2)
                throw new ArgumentException("Array length can't be less than number of selected elements");
            foreach(int i in new MyRange(0, t.Count))
            {
                foreach(int j in new MyRange(i+ 1, t.Count))
                {
                    yield return (t[i], t[j]);
                }
            }
        }



        public static IEnumerable<IEnumerable<T>> Split<T>(this IEnumerable<T> array, int size)
        {
            for (int i = 0; i < (float)array.Count() / size; i++)
            {
                yield return array.Skip(i * size).Take(size);
            }
        }

        public static IEnumerable<List<T>> SplitAtIndex<T>(this List<T> array, int index)
        {
            if (index == 0) throw new ArgumentException($"{nameof(index)} must be a non-zero integer");
            else if (index > 0)
            {
                index %= array.Count;
                yield return array.Take(index).ToList();
                yield return array.Skip(index).ToList();

            }
            else
            {
                index *= -1;
                index %= array.Count;
                yield return array.SkipLast(index).ToList();
                yield return array.TakeLast(index).ToList();
            }
        }

        public static string[] ToStringArray(this char[][] array)
        {
            var tmp = new string[array.GetLength(0)];

            for (int i = 0; i < tmp.Length; i++)
            {
                tmp[i] = array[i].JoinAsStrings();
            }
            return tmp;
        }

        public static IEnumerable<CompassDirection> GetMoves(this IEnumerable<char> s, bool flipY = false)
        {
            foreach (var c in s)
            {
                CompassDirection dir;
                switch (c)
                {
                    case 'v':
                    case 'V':
                        dir = S;
                        if (flipY) dir = N;
                        break;
                    case '^':
                        dir = N;
                        if (flipY) dir = S;
                        break;
                    case '<': dir = W; break;
                    case '>': dir = E; break;
                    default: continue;
                }

                yield return dir;
            }
        }

        /// <summary>
        /// Rotates an IEnumerable by the requested amount
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="rotations">Number of steps to take, positive numbers move indices down (first item moves to end of array), negative numbers move them up (item at end moves to start)</param>
        /// <returns></returns>
        public static IEnumerable<T> Rotate<T>(this IEnumerable<T> array, int rotations)
        {
            for (int i = 0; i < array.Count(); i++)
            {
                yield return i + rotations >= 0 ? array.ElementAt((i + rotations) % array.Count()) : array.ElementAt((i + rotations) + array.Count());
            }
        }

        // https://stackoverflow.com/questions/49190830/is-it-possible-for-string-split-to-return-tuple
        public static void Deconstruct<T>(this IList<T> list, out T first, out IList<T> rest)
        {
            first = list.Count > 0 ? list[0] : default; // or throw
            rest = list.Skip(1).ToList();
        }

        public static void Deconstruct<T>(this IList<T> list, out T first, out T second, out IList<T> rest)
        {
            first = list.Count > 0 ? list[0] : default; // or throw
            second = list.Count > 1 ? list[1] : default; // or throw
            rest = list.Skip(2).ToList();
        }

        public static (int x, int y) Add(this (int x, int y) a, (int x, int y) b) => (a.x + b.x, a.y + b.y);

        public static (int x, int y, int z) Add(this (int x, int y, int z) a, (int x, int y, int z) b) => (a.x + b.x, a.y + b.y, a.z + b.z);

        public static (int x, int y, int z, int w) Add(this (int x, int y, int z, int w) a, (int x, int y, int z, int w) b) => (a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);

        public static (long x, long y) Add(this (long x, long y) a, (long x, long y) b) => (a.x + b.x, a.y + b.y);

        public static (long x, long y, long z) Add(this (long x, long y, long z) a, (long x, long y, long z) b) => (a.x + b.x, a.y + b.y, a.z + b.z);

        public static (long x, long y, long z, long w) Add(this (long x, long y, long z, long w) a, (long x, long y, long z, long w) b) => (a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);

        //https://stackoverflow.com/questions/2641326/finding-all-positions-of-substring-in-a-larger-string-in-c-sharp
        public static IEnumerable<int> AllIndexesOf(this string str, string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("the string to find may not be empty", nameof(value));
            for (int index = 0; ; index++)
            {
                index = str.IndexOf(value, index);
                if (index == -1)
                    break;
                yield return index;
            }
        }

        public static IEnumerable<int> AllIndexesOf(this string str, char value)
        {
            for (int index = 0; ; index++)
            {
                index = str.IndexOf(value, index);
                if (index == -1)
                    break;
                yield return index;
            }
        }

        public static string HexStringToBinary(this string Hexstring)
        {
            return string.Join(string.Empty, Hexstring.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));
        }

        public enum CompassDirection
        {
            N = 0,
            NE = 45,
            E = 90,
            SE = 135,
            S = 180,
            SW = 225,
            W = 270,
            NW = 315
        }

        public static (int x, int y) Move(this (int, int) start, CompassDirection Direction, bool flipY = false, int distance = 1)
        {
            if (flipY)
            {
                return (Direction) switch
                {
                    N => start.Add((0, -distance)),
                    NE => start.Add((distance, -distance)),
                    E => start.Add((distance, 0)),
                    SE => start.Add((distance, distance)),
                    S => start.Add((0, distance)),
                    SW => start.Add((-distance, distance)),
                    W => start.Add((-distance, 0)),
                    NW => start.Add((-distance, -distance)),
                    _ => throw new ArgumentException("Direction is not valid", nameof(Direction))
                };
            }
            else
            {
                return (Direction) switch
                {
                    N => start.Add((0, distance)),
                    NE => start.Add((distance, distance)),
                    E => start.Add((distance, 0)),
                    SE => start.Add((distance, -distance)),
                    S => start.Add((0, -distance)),
                    SW => start.Add((-distance, -distance)),
                    W => start.Add((-distance, 0)),
                    NW => start.Add((-distance, distance)),
                    _ => throw new ArgumentException("Direction is not valid", nameof(Direction))
                };
            }
        }

        public static IEnumerable<(CompassDirection dir, Coordinate2D loc)> GetNeighborCoordsWithDirection(this Coordinate2D start, bool flipY = false, bool includeDiagonals = false)
        {
            yield return (N, start + (0, flipY ? 1 : -1));
            if (includeDiagonals) yield return (NE, start + (1, flipY ? 1 : -1));
            yield return (E, start + (1, 0));
            if (includeDiagonals) yield return (SE, start + (1, flipY ? -1 : 1));
            yield return (S, start + (0, flipY ? -1 : 1));
            if (includeDiagonals) yield return (SW, start + (-1, flipY ? -1 : 1));
            yield return (W, start + (-1, 0));
            if (includeDiagonals) yield return (NW, start + (-1, flipY ? 1 : -1));
        }

        public static Coordinate2D Move(this Coordinate2D start, CompassDirection Direction, bool flipY = false, int distance = 1)
        {
            if (flipY)
            {
                return (Direction) switch
                {
                    N => start + (0, -distance),
                    NE => start + (distance, -distance),
                    E => start + (distance, 0),
                    SE => start + (distance, distance),
                    S => start + (0, distance),
                    SW => start + (-distance, distance),
                    W => start + (-distance, 0),
                    NW => start + (-distance, -distance),
                    _ => throw new ArgumentException("Direction is not valid", nameof(Direction))
                };
            }
            else
            {
                return (Direction) switch
                {
                    N => start + (0, distance),
                    NE => start + (distance, distance),
                    E => start + (distance, 0),
                    SE => start + (distance, -distance),
                    S => start + (0, -distance),
                    SW => start + (-distance, -distance),
                    W => start + (-distance, 0),
                    NW => start + (-distance, distance),
                    _ => throw new ArgumentException("Direction is not valid", nameof(Direction))
                };
            }
        }

        public static IEnumerable<(CompassDirection dir, Coordinate2DL loc)> GetNeighborCoordsWithDirection(this Coordinate2DL start, bool flipY = false, bool includeDiagonals = false)
        {
            yield return (N, start + (0, flipY ? 1 : -1));
            if (includeDiagonals) yield return (NE, start + (1, flipY ? 1 : -1));
            yield return (E, start + (1, 0));
            if (includeDiagonals) yield return (SE, start + (1, flipY ? -1 : 1));
            yield return (S, start + (0, flipY ? -1 : 1));
            if (includeDiagonals) yield return (SW, start + (-1, flipY ? -1 : 1));
            yield return (W, start + (-1, 0));
            if (includeDiagonals) yield return (NW, start + (-1, flipY ? 1 : -1));
        }

        public static Coordinate2DL Move(this Coordinate2DL start, CompassDirection Direction, bool flipY = false, long distance = 1)
        {
            if (flipY)
            {
                return (Direction) switch
                {
                    N => start + (0, -distance),
                    NE => start + (distance, -distance),
                    E => start + (distance, 0),
                    SE => start + (distance, distance),
                    S => start + (0, distance),
                    SW => start + (-distance, distance),
                    W => start + (-distance, 0),
                    NW => start + (-distance, -distance),
                    _ => throw new ArgumentException("Direction is not valid", nameof(Direction))
                };
            }
            else
            {
                return (Direction) switch
                {
                    N => start + (0, distance),
                    NE => start + (distance, distance),
                    E => start + (distance, 0),
                    SE => start + (distance, -distance),
                    S => start + (0, -distance),
                    SW => start + (-distance, -distance),
                    W => start + (-distance, 0),
                    NW => start + (-distance, distance),
                    _ => throw new ArgumentException("Direction is not valid", nameof(Direction))
                };
            }
        }


        public static CompassDirection Turn(this CompassDirection value, string turnDir, int degrees = 90)
        {
            return (turnDir.ToLower()) switch
            {
                "l" or "ccw" => (CompassDirection)(((int)value - degrees + 360) % 360),
                "r" or "cw" => (CompassDirection)(((int)value + degrees) % 360),
                _ => throw new ArgumentException("Value must be L, R, CCW, or CW", nameof(turnDir)),
            };
        }

        public static T GetDirection<T>(this Dictionary<(int, int), T> values, (int, int) location, CompassDirection Direction, T defaultVal = default(T), int distance = 1, bool flipY = false)
        {
            var n = location.Move(Direction, flipY: flipY, distance: distance);
            return values.GetValueOrDefault(n, defaultVal);
        }

        public static T GetDirection<T>(this Dictionary<Coordinate2D, T> values, Coordinate2D location, CompassDirection Direction, T defaultVal = default(T), int distance = 1, bool flipY = false)
        {
            var n = location.Move(Direction, flipY: flipY, distance: distance);
            return values.GetValueOrDefault(n, defaultVal);
        }

        public static List<T> Get2dNeighborVals<T>(this Dictionary<(int, int), T> values, (int, int) location, T defaultVal, bool includeDiagonals = false)
        {
            List<T> res =
            [
                values.GetDirection(location, N, defaultVal),
                values.GetDirection(location, E, defaultVal),
                values.GetDirection(location, S, defaultVal),
                values.GetDirection(location, W, defaultVal)
            ];

            if (includeDiagonals)
            {
                res.Add(values.GetDirection(location, NW, defaultVal));
                res.Add(values.GetDirection(location, NE, defaultVal));
                res.Add(values.GetDirection(location, SE, defaultVal));
                res.Add(values.GetDirection(location, SW, defaultVal));
            }


            return res;
        }

        public static List<T> Get2dNeighborVals<T>(this Dictionary<Coordinate2D, T> values, Coordinate2D location, T defaultVal, bool includeDiagonals = false)
        {
            List<T> res = new()
            {
                values.GetDirection(location, N, defaultVal),
                values.GetDirection(location, E, defaultVal),
                values.GetDirection(location, S, defaultVal),
                values.GetDirection(location, W, defaultVal)
            };

            if (includeDiagonals)
            {
                res.Add(values.GetDirection(location, NW, defaultVal));
                res.Add(values.GetDirection(location, NE, defaultVal));
                res.Add(values.GetDirection(location, SE, defaultVal));
                res.Add(values.GetDirection(location, SW, defaultVal));
            }

            return res;
        }



        public static List<K> KeyList<K, V>(this Dictionary<K, V> dictionary, bool sorted = false)
        {
            List<K> keyList = [.. dictionary.Keys];

            if (sorted) keyList.Sort();

            return keyList;
        }

        public static List<V> ValueList<K, V>(this Dictionary<K, V> dictionary, bool sorted = false)
        {
            List<V> valueList = [.. dictionary.Values];

            if (sorted) valueList.Sort();

            return valueList;
        }

        public static List<Coordinate2D> Neighbors(this Coordinate2D val, bool includeDiagonals = false, int dist = 1)
        {
            var tmp = new List<Coordinate2D>()
            {
                new(val.x - dist, val.y),
                new(val.x + dist, val.y),
                new(val.x, val.y - dist),
                new(val.x, val.y + dist),
            };
            if (includeDiagonals)
            {
                tmp.AddRange(new List<Coordinate2D>()
                {
                    new(val.x - dist, val.y - dist),
                    new(val.x + dist, val.y - dist),
                    new(val.x - dist, val.y + dist),
                    new(val.x + dist, val.y + dist),
                });
            }
            return tmp;
        }

        public static IEnumerable<Coordinate2D> ManDistSquare(int dist)
        {
            for(int y = -dist; y <= dist; y++)
            {
                for(int x = Math.Abs(y) - dist; Math.Abs(x) + Math.Abs(y) <= dist; x++)
                {
                    yield return (x, y);
                }
            }
        }

        public static IEnumerable<Coordinate2D> ManDistSquareEdge(this Coordinate2D val, int dist)
        {
            for (int y = -dist; y <= dist; y++)
            {
                int x = Math.Abs(y) - dist;
                yield return val + (x, y);
                if(x != 0) yield return val + (-x, y);
            }
        }

        public static IEnumerable<Coordinate3D> GetImmediateNeighbors(this Coordinate3D self)
        {
            yield return (self.x + 1, self.y, self.z);
            yield return (self.x - 1, self.y, self.z);
            yield return (self.x, self.y + 1, self.z);
            yield return (self.x, self.y - 1, self.z);
            yield return (self.x, self.y, self.z + 1);
            yield return (self.x, self.y, self.z - 1);
        }

        public static (Dictionary<Coordinate2D, char> map, int maxX, int maxY) GenerateMap(this string self, bool discardDot = true, bool startAt1 = false)
        {
            var lines = self.SplitByNewline();
            int maxX = 0;
            int maxY = lines.Count - 1;
            Dictionary<Coordinate2D, char> res = new();

            for (int i = 0; i < lines.Count; i++)
            {
                maxX = Math.Max(maxX, lines[i].Length - 1);
                for (int j = 0; j < lines[i].Length; j++)
                {
                    if (!discardDot || lines[i][j] != '.')
                    {
                        if (startAt1) res[(j + 1, i + 1)] = lines[i][j];
                        else res[(j, i)] = lines[i][j];
                    }
                }
            }
            if (startAt1)
            {
                maxX++;
                maxY++;
            }
            return (res, maxX, maxY);
        }

        public static (Dictionary<Coordinate2DL, char> map, long maxX, long maxY) GenerateLongMap(this string self, bool discardDot = true, bool startAt1 = false)
        {
            var lines = self.SplitByNewline();
            int maxX = 0;
            int maxY = lines.Count - 1;
            Dictionary<Coordinate2DL, char> res = new();

            for (int i = 0; i < lines.Count; i++)
            {
                maxX = Math.Max(maxX, lines[i].Length - 1);
                for (int j = 0; j < lines[i].Length; j++)
                {
                    if (!discardDot || lines[i][j] != '.')
                    {
                        if (startAt1) res[(j + 1, i + 1)] = lines[i][j];
                        else res[(j, i)] = lines[i][j];
                    }
                }
            }
            if (startAt1)
            {
                maxX++;
                maxY++;
            }
            return (res, maxX, maxY);
        }


        public static (Dictionary<Coordinate2D, int> map, int maxX, int maxY) GenerateIntMap(this string self, bool discardDot = true)
        {
            var lines = self.SplitByNewline();
            int maxX = 0;
            int maxY = lines.Count - 1;
            Dictionary<Coordinate2D, int> res = new();

            for (int i = 0; i < lines.Count; i++)
            {
                maxX = Math.Max(maxX, lines[i].Length - 1);
                for (int j = 0; j < lines[i].Length; j++)
                {
                    if (!discardDot || lines[i][j] != '.')
                    {
                        res[(j, i)] = int.Parse(lines[i][j].ToString());
                    }
                }
            }

            return (res, maxX, maxY);
        }

        public static string StringFromMap<TValue>(this Dictionary<Coordinate2D, TValue> self, int maxX, int maxY, bool AssumeEmptyIsDot = true)
        {
            StringBuilder sb = new();
            for (int y = 0; y <= maxY; y++)
            {
                for (int x = 0; x <= maxX; x++)
                {
                    if (self.TryGetValue((x, y), out TValue val))
                    {
                        sb.Append(val);
                    }
                    else if (AssumeEmptyIsDot)
                    {
                        sb.Append(".");
                    }
                    else
                    {
                        sb.Append(string.Empty);
                    }
                }
                sb.Append("\n");
            }

            return sb.ToString();
        }

        public static string StringFromMap<TValue>(this Dictionary<Coordinate2D, TValue> self, bool AssumeEmptyIsDot = true)
        {
            int maxX = self.Max(a => a.Key.x);
            int minX = self.Min(a => a.Key.x);
            int maxY = self.Max(a => a.Key.y);
            int minY = self.Min(a => a.Key.y);

            StringBuilder sb = new();
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (self.TryGetValue((x, y), out TValue val))
                    {
                        sb.Append(val);
                    }
                    else if (AssumeEmptyIsDot)
                    {
                        sb.Append(".");
                    }
                    else
                    {
                        sb.Append(string.Empty);
                    }
                }
                sb.Append("\n");
            }

            return sb.ToString();
        }

        public static (HashSet<Coordinate2D>, int MaxX, int MaxY) PointCloudFromString(this string self)
        {
            HashSet<Coordinate2D> res = new();

            int x = 0;
            int y = 0;
            int maxX = 0;
            int maxY = 0;
            for (int i = 0; i < self.Length; i++)
            {
                switch (self[i])
                {
                    case '.': break;
                    case '\n':
                        x = -1;
                        y++;
                        break;
                    default:
                        res.Add((x, y));
                        maxX = Math.Max(x, maxX);
                        maxY = Math.Max(y, maxY);
                        break;
                }
                x++;
            }

            return (res, maxX, maxY);
        }

        public static string StringFromPointCloud(this HashSet<Coordinate2D> self, int maxX, int maxY, char nonEmpty = '#')
        {
            StringBuilder sb = new();
            for (int y = 0; y <= maxY; y++)
            {
                for (int x = 0; x <= maxX; x++)
                {
                    if (self.Contains((x, y)))
                    {
                        sb.Append(nonEmpty);
                    }
                    else
                    {
                        sb.Append(".");
                    }
                }
                sb.Append("\n");
            }

            return sb.ToString();
        }

        public static string StringFromMatrix<T>(T[][] A)
        {
            StringBuilder sb = new();
            for(int i = 0; i < A.Length; i++)
            {
                for(int j = 0; j < A[i].Length; j++)
                {
                    sb.Append($"{A[i][j].ToString()}, ");
                }
                sb.Append("\n");
            }
            return sb.ToString();
        }

        public static bool BoundsCheck(this Coordinate2D self, int maxX, int maxY, int minX = 0, int minY = 0)
        {
            return self.x >= minX
                && self.x <= maxX
                && self.y >= minY
                && self.y <= maxY;
        }


        public static Coordinate2D MidPoint(this Coordinate2D self, Coordinate2D other)
        {
            var dx = (self.x + other.x)/2;
            var dy = (self.y + other.y)/2;
            return (dx, dy);
        }

        public static Coordinate2DL MidPoint(this Coordinate2DL self, Coordinate2DL other)
        {
            var dx = (self.x + other.x) / 2;
            var dy = (self.y + other.y) / 2;
            return (dx, dy);
        }

        public static Coordinate2D stepThrough(Coordinate2D start, Coordinate2D midPoint)
        {
            var d = start.Delta(midPoint);
            return midPoint + d;
        }
    }



    public class Coordinate2D
    {
        public static readonly Coordinate2D origin = new(0, 0);
        public static readonly Coordinate2D unit_x = new(1, 0);
        public static readonly Coordinate2D unit_y = new(0, 1);
        public readonly int x;
        public readonly int y;

        public Coordinate2D()
        {
            this.x = new();
            this.y = new();
        }

        public Coordinate2D(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public Coordinate2D((int x, int y) coord)
        {
            this.x = coord.x;
            this.y = coord.y;
        }

        public Coordinate2D(string StringPair)
        {
            var t = StringPair.Split(',');
            x = int.Parse(t[0]);
            y = int.Parse(t[1]);
        }

        public Coordinate2D(Complex complex)
        {
            x = (int)complex.Real;
            y = (int)complex.Imaginary;
        }

        public Coordinate2D RotateCW(int degrees, Coordinate2D center)
        {
            Coordinate2D offset = center - this;
            return center + offset.RotateCW(degrees);
        }
        public Coordinate2D RotateCW(int degrees)
        {
            return ((degrees / 90) % 4) switch
            {
                0 => this,
                1 => RotateCW(),
                2 => -this,
                3 => RotateCCW(),
                _ => this,
            };
        }

        private Coordinate2D RotateCW()
        {
            return new Coordinate2D(y, -x);
        }

        public Coordinate2D RotateCCW(int degrees, Coordinate2D center)
        {
            Coordinate2D offset = center - this;
            return center + offset.RotateCCW(degrees);
        }
        public Coordinate2D RotateCCW(int degrees)
        {
            return ((degrees / 90) % 4) switch
            {
                0 => this,
                1 => RotateCCW(),
                2 => -this,
                3 => RotateCW(),
                _ => this,
            };
        }

        private Coordinate2D RotateCCW()
        {
            return new Coordinate2D(-y, x);
        }

        public static Coordinate2D operator +(Coordinate2D a) => a;
        public static Coordinate2D operator +(Coordinate2D a, Coordinate2D b) => new(a.x + b.x, a.y + b.y);
        public static Coordinate2D operator -(Coordinate2D a) => new(-a.x, -a.y);
        public static Coordinate2D operator -(Coordinate2D a, Coordinate2D b) => a + (-b);
        public static Coordinate2D operator *(int scale, Coordinate2D a) => new(scale * a.x, scale * a.y);
        public static bool operator ==(Coordinate2D a, Coordinate2D b) => (a.x == b.x && a.y == b.y);
        public static bool operator !=(Coordinate2D a, Coordinate2D b) => (a.x != b.x || a.y != b.y);

        public static implicit operator Coordinate2D((int x, int y) a) => new(a.x, a.y);

        public static implicit operator (int x, int y)(Coordinate2D a) => (a.x, a.y);

        public int ManDistance() => Math.Abs(x) + Math.Abs(y);

        public int ManDistance(Coordinate2D other) => Math.Abs(this.x - other.x) + Math.Abs(this.y - other.y);

        public (int dX, int dY) Delta(Coordinate2D other) => (other.x - this.x, other.y - this.y);

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != typeof(Coordinate2D)) return false;
            return this == (Coordinate2D)obj;
        }

        public override int GetHashCode()
        {
            return (10000 * x + y).GetHashCode();
        }

        public override string ToString()
        {
            return string.Concat("(", x, ", ", y, ")");
        }
        public void Deconstruct(out int xVal, out int yVal)
        {
            xVal = x;
            yVal = y;
        }

    }


    public class Coordinate2DL
    {
        public static readonly Coordinate2DL origin = new(0, 0);
        public static readonly Coordinate2DL unit_x = new(1, 0);
        public static readonly Coordinate2DL unit_y = new(0, 1);
        public readonly long x;
        public readonly long y;

        public Coordinate2DL()
        {
            this.x = new();
            this.y = new();
        }

        public Coordinate2DL(long x, long y)
        {
            this.x = x;
            this.y = y;
        }

        public Coordinate2DL((long x, long y) coord)
        {
            this.x = coord.x;
            this.y = coord.y;
        }

        public Coordinate2DL(string StringPair)
        {
            var t = StringPair.Split(',');
            x = long.Parse(t[0]);
            y = long.Parse(t[1]);
        }

        public Coordinate2DL RotateCW(int degrees, Coordinate2DL center)
        {
            Coordinate2DL offset = center - this;
            return center + offset.RotateCW(degrees);
        }
        public Coordinate2DL RotateCW(int degrees)
        {
            return ((degrees / 90) % 4) switch
            {
                0 => this,
                1 => RotateCW(),
                2 => -this,
                3 => RotateCCW(),
                _ => this,
            };
        }

        private Coordinate2DL RotateCW()
        {
            return new Coordinate2DL(y, -x);
        }

        public Coordinate2DL RotateCCW(int degrees, Coordinate2DL center)
        {
            Coordinate2DL offset = center - this;
            return center + offset.RotateCCW(degrees);
        }
        public Coordinate2DL RotateCCW(int degrees)
        {
            return ((degrees / 90) % 4) switch
            {
                0 => this,
                1 => RotateCCW(),
                2 => -this,
                3 => RotateCW(),
                _ => this,
            };
        }

        private Coordinate2DL RotateCCW()
        {
            return new Coordinate2DL(-y, x);
        }

        public static Coordinate2DL operator +(Coordinate2DL a) => a;
        public static Coordinate2DL operator +(Coordinate2DL a, Coordinate2DL b) => new(a.x + b.x, a.y + b.y);
        public static Coordinate2DL operator -(Coordinate2DL a) => new(-a.x, -a.y);
        public static Coordinate2DL operator -(Coordinate2DL a, Coordinate2DL b) => a + (-b);
        public static Coordinate2DL operator *(long scale, Coordinate2DL a) => new(scale * a.x, scale * a.y);
        public static bool operator ==(Coordinate2DL a, Coordinate2DL b) => (a.x == b.x && a.y == b.y);
        public static bool operator !=(Coordinate2DL a, Coordinate2DL b) => (a.x != b.x || a.y != b.y);

        public static implicit operator Coordinate2DL((long x, long y) a) => new(a.x, a.y);

        public static implicit operator (long x, long y)(Coordinate2DL a) => (a.x, a.y);

        public long ManDistance(Coordinate2DL other)
        {
            long x = Math.Abs(this.x - other.x);
            long y = Math.Abs(this.y - other.y);
            return x + y;
        }
        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != typeof(Coordinate2DL)) return false;
            return this == (Coordinate2DL)obj;
        }

        public override int GetHashCode()
        {
            return (100 * x + y).GetHashCode();
        }

        public override string ToString()
        {
            return string.Concat("(", x, ", ", y, ")");
        }

        public void Deconstruct(out long xVal, out long yVal)
        {
            xVal = x;
            yVal = y;
        }

    }

    public class Coordinate3D
    {
        public readonly int x;
        public readonly int y;
        public readonly int z;

        public Coordinate3D(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Coordinate3D(string stringformat)
        {
            var n = stringformat.ExtractInts().ToArray();
            x = n[0];
            y = n[1];
            z = n[2];
        }

        public static implicit operator Coordinate3D((int x, int y, int z) a) => new(a.x, a.y, a.z);

        public static implicit operator (int x, int y, int z)(Coordinate3D a) => (a.x, a.y, a.z);
        public static Coordinate3D operator +(Coordinate3D a) => a;
        public static Coordinate3D operator +(Coordinate3D a, Coordinate3D b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Coordinate3D operator -(Coordinate3D a) => new(-a.x, -a.y, -a.z);
        public static Coordinate3D operator -(Coordinate3D a, Coordinate3D b) => a + (-b);
        public static bool operator ==(Coordinate3D a, Coordinate3D b) => (a.x == b.x && a.y == b.y && a.z == b.z);
        public static bool operator !=(Coordinate3D a, Coordinate3D b) => (a.x != b.x || a.y != b.y || a.z != b.z);

        public int ManhattanDistance(Coordinate3D other) => (int)(Math.Abs(x - other.x) + Math.Abs(y - other.y) + Math.Abs(z - other.z));
        public int ManhattanMagnitude() => Math.Abs(x) + Math.Abs(y) + Math.Abs(z);
        public double EuclidDistance(Coordinate3D other) => Math.Sqrt(Math.Pow(other.x - this.x, 2) + Math.Pow(other.y - this.y, 2) + Math.Pow(other.z - this.z, 2));

        public override bool Equals(object obj)
        {
            if (obj.GetType() != typeof(Coordinate3D)) return false;
            return this == (Coordinate3D)obj;
        }

        public override int GetHashCode()
        {
            //Primes times coordinates for fewer collisions
            return (137 * x + 149 * y + 163 * z);
        }
        public override string ToString()
        {
            return $"{x}, {y}, {z}";
        }

        public static Coordinate3D[] GetNeighbors()
        {
            return neighbors3D;
        }

        internal void Deconstruct(out int x, out int y, out int z)
        {
            x = this.x;
            y = this.y;
            z = this.z;
        }

        private static readonly Coordinate3D[] neighbors3D =
        {
            (-1,-1,-1),(-1,-1,0),(-1,-1,1),(-1,0,-1),(-1,0,0),(-1,0,1),(-1,1,-1),(-1,1,0),(-1,1,1),
            (0,-1,-1), (0,-1,0), (0,-1,1), (0,0,-1),          (0,0,1), (0,1,-1), (0,1,0), (0,1,1),
            (1,-1,-1), (1,-1,0), (1,-1,1), (1,0,-1), (1,0,0), (1,0,1), (1,1,-1), (1,1,0), (1,1,1)
        };

        public List<Coordinate3D> Rotations => new()
        {
            (x,y,z),
            (x,z,-y),
            (x,-y,-z),
            (x,-z,y),
            (y,x,-z),
            (y,z,x),
            (y,-x,z),
            (y,-z,-x),
            (z,x,y),
            (z,y,-x),
            (z,-x,-y),
            (z,-y,x),
            (-x,y,-z),
            (-x,z,y),
            (-x,-y,z),
            (-x,-z,-y),
            (-y,x,z),
            (-y,z,-x),
            (-y,-x,-z),
            (-y,-z,x),
            (-z,x,-y),
            (-z,y,x),
            (-z,-x,y),
            (-z,-y,-x)
        };
    }

    public class Coordinate3DL
    {
        public readonly long x;
        public readonly long y;
        public readonly long z;

        public Coordinate3DL(long x, long y, long z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Coordinate3DL(string stringformat)
        {
            var n = stringformat.ExtractLongs().ToArray();
            x = n[0];
            y = n[1];
            z = n[2];
        }

        public static implicit operator Coordinate3DL((long x, long y, long z) a) => new(a.x, a.y, a.z);

        public static implicit operator (long x, long y, long z)(Coordinate3DL a) => (a.x, a.y, a.z);
        public static Coordinate3DL operator +(Coordinate3DL a) => a;
        public static Coordinate3DL operator +(Coordinate3DL a, Coordinate3DL b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Coordinate3DL operator -(Coordinate3DL a) => new(-a.x, -a.y, -a.z);
        public static Coordinate3DL operator -(Coordinate3DL a, Coordinate3DL b) => a + (-b);
        public static bool operator ==(Coordinate3DL a, Coordinate3DL b) => (a.x == b.x && a.y == b.y && a.z == b.z);
        public static bool operator !=(Coordinate3DL a, Coordinate3DL b) => (a.x != b.x || a.y != b.y || a.z != b.z);

        public long ManhattanDistance(Coordinate3DL other) => (long)(Math.Abs(x - other.x) + Math.Abs(y - other.y) + Math.Abs(z - other.z));
        public long ManhattanMagnitude() => Math.Abs(x) + Math.Abs(y) + Math.Abs(z);
        public double EuclidDistance(Coordinate3DL other) => Math.Sqrt(Math.Pow(other.x - this.x, 2) + Math.Pow(other.y - this.y, 2) + Math.Pow(other.z - this.z, 2));

        public override bool Equals(object obj)
        {
            if (obj.GetType() != typeof(Coordinate3DL)) return false;
            return this == (Coordinate3DL)obj;
        }

        public override int GetHashCode()
        {
            //Primes times coordinates for fewer collisions
            return (int)(137 * x + 149 * y + 163 * z);
        }
        public override string ToString()
        {
            return $"{x}, {y}, {z}";
        }

        public static Coordinate3DL[] GetNeighbors()
        {
            return neighbors3D;
        }

        internal void Deconstruct(out long x, out long y, out long z)
        {
            x = this.x;
            y = this.y;
            z = this.z;
        }

        private static readonly Coordinate3DL[] neighbors3D =
        {
            (-1,-1,-1),(-1,-1,0),(-1,-1,1),(-1,0,-1),(-1,0,0),(-1,0,1),(-1,1,-1),(-1,1,0),(-1,1,1),
            (0,-1,-1), (0,-1,0), (0,-1,1), (0,0,-1),          (0,0,1), (0,1,-1), (0,1,0), (0,1,1),
            (1,-1,-1), (1,-1,0), (1,-1,1), (1,0,-1), (1,0,0), (1,0,1), (1,1,-1), (1,1,0), (1,1,1)
        };

        public List<Coordinate3DL> Rotations => new()
        {
            (x,y,z),
            (x,z,-y),
            (x,-y,-z),
            (x,-z,y),
            (y,x,-z),
            (y,z,x),
            (y,-x,z),
            (y,-z,-x),
            (z,x,y),
            (z,y,-x),
            (z,-x,-y),
            (z,-y,x),
            (-x,y,-z),
            (-x,z,y),
            (-x,-y,z),
            (-x,-z,-y),
            (-y,x,z),
            (-y,z,-x),
            (-y,-x,-z),
            (-y,-z,x),
            (-z,x,-y),
            (-z,y,x),
            (-z,-x,y),
            (-z,-y,-x)
        };
    }



    public class Coordinate4D
    {
        readonly int x;
        readonly int y;
        readonly int z;
        readonly int w;

        public Coordinate4D(int x, int y, int z, int w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static implicit operator Coordinate4D((int x, int y, int z, int w) a) => new(a.x, a.y, a.z, a.w);

        public static implicit operator (int x, int y, int z, int w)(Coordinate4D a) => (a.x, a.y, a.z, a.w);
        public static Coordinate4D operator +(Coordinate4D a) => a;
        public static Coordinate4D operator +(Coordinate4D a, Coordinate4D b) => new(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        public static Coordinate4D operator -(Coordinate4D a) => new(-a.x, -a.y, -a.z, -a.w);
        public static Coordinate4D operator -(Coordinate4D a, Coordinate4D b) => a + (-b);
        public static bool operator ==(Coordinate4D a, Coordinate4D b) => (a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w);
        public static bool operator !=(Coordinate4D a, Coordinate4D b) => (a.x != b.x || a.y != b.y || a.z != b.z || a.z != b.z);

        public int ManhattanDistance(Coordinate4D other) => (int)(Math.Abs(x - other.x) + Math.Abs(y - other.y) + Math.Abs(z - other.z) + Math.Abs(w - other.w));

        public override bool Equals(object obj)
        {
            if (obj.GetType() != typeof(Coordinate4D)) return false;
            return this == (Coordinate4D)obj;
        }

        public override string ToString() => $"({x}, {y}, {z}, {w})";

        public override int GetHashCode()
        {
            return (137 * x + 149 * y + 163 * z + 179 * w);
        }


        public static Coordinate4D[] GetNeighbors()
        {
            if (neighbors != null) return neighbors;

            List<Coordinate4D> neighborList = new();

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        for (int w = -1; w <= 1; w++)
                        {
                            if (!((0 == x) && (0 == y) && (0 == z) && (0 == w)))
                            {
                                neighborList.Add((x, y, z, w));
                            }
                        }
                    }
                }
            }

            neighbors = neighborList.ToArray();
            return neighbors;
        }



        private static Coordinate4D[] neighbors;
    }

    public class SemiBinaryTree<T>
    {
        public BinaryTreeNode<T> Root;

        public IEnumerable<BinaryTreeNode<T>> BFSTraverse()
        {
            Queue<BinaryTreeNode<T>> queue = new();
            HashSet<BinaryTreeNode<T>> explored = new();
            queue.Enqueue(this.Root);
            explored.Add(this.Root);
            while (queue.TryDequeue(out BinaryTreeNode<T> next))
            {
                if (explored.Add(next.Left)) queue.Enqueue(next.Left);
                if (explored.Add(next.Right)) queue.Enqueue(next.Right);
                yield return next;
            }
        }

        public IEnumerable<BinaryTreeNode<T>> DFSTraverse()
        {
            Stack<BinaryTreeNode<T>> stack = new();
            HashSet<BinaryTreeNode<T>> explored = new();
            stack.Push(this.Root);
            explored.Add(this.Root);
            while (stack.TryPop(out BinaryTreeNode<T> next))
            {
                if (explored.Add(next.Left)) stack.Push(next.Right);
                if (explored.Add(next.Right)) stack.Push(next.Left);
                yield return next;
            }
        }

        int Count => this.BFSTraverse().Count();
    }

    public class BinaryTreeNode<T>
    {
        public T Value;
        public BinaryTreeNode<T> Left;
        public BinaryTreeNode<T> Right;
        public BinaryTreeNode<T> Parent;
    }


    /// <summary>
    /// A somewhat usable range class with comparison (on start element), equality (starts and ends both match), overlap/join, and enumeration
    /// </summary>
    public class MyRange : IComparable<MyRange>, IEquatable<MyRange>, IEnumerable<long>
    {
        public long Start;
        public long End;
        public long Len => End - Start;

        public MyRange(long Start, long End)
        {
            this.Start = Start;
            this.End = End;
        }

        //Forced Deep Copy
        public MyRange(MyRange other)
        {
            this.Start = other.Start;
            this.End = other.End;
        }

        public bool Overlap(MyRange other, out MyRange joined)
        {
            if(this.Start > other.End || other.Start > this.End)
            {
                joined = default;
                return false;
            }

            long newStart = Math.Min(this.Start, other.Start);
            long newEnd = Math.Max(this.End, other.End);

            joined = new(newStart, newEnd);
            return true;
        }

        public override string ToString()
        {
            return $"[{Start}, {End}] ({Len})";
        }

        public int CompareTo(MyRange other)
        {
            return Start.CompareTo(other.Start);
        }

        public bool Equals(MyRange other)
        {
            return Start == other.Start && End == other.End;
        }

        public IEnumerator<long> GetEnumerator() => new RangeEnum(this);

        IEnumerator IEnumerable.GetEnumerator()
        {
            return (IEnumerator)GetEnumerator();
        }

        class RangeEnum : IEnumerator<long>
        {
            private long _pos;
            private MyRange _range;

            public RangeEnum(MyRange r)
            {
                _range = r;
                _pos = -1;
            }

            public long Current => _range.Start + _pos;

            object IEnumerator.Current => Current;

            void IDisposable.Dispose() { }

            public bool MoveNext()
            {
                if (_range.Start > _range.End) return false;
                _pos++;
                return  _range.Start + _pos < _range.End;
            }

            public void Reset()
            {
                _pos = -1;
            }
        }
    }

    public class MultiRange : IEnumerable<MyRange>
    {
        public List<MyRange> Ranges = new();

        public MultiRange() { }

        public MultiRange(IEnumerable<MyRange> Ranges)
        {
            this.Ranges = new(Ranges);
        }

        public MultiRange(MultiRange other)
        {
            foreach (var r in other.Ranges)
            {
                MyRange n = new(r);
                Ranges.Add(n);
            }
        }

        public void Merge()
        {
            var merged = new MultiRange();

            this.Ranges.Sort();

            merged.Add(this.Ranges[0]);

            foreach(var cur in this.Ranges.Skip(1))
            {
                var last = merged.Ranges[^1];
                if(cur.Overlap(last, out var newRange))
                {
                    merged.Ranges[^1] = newRange;
                }
                else
                {
                    merged.Add(cur);
                }
            }

            this.Ranges = merged.Ranges;
        }


        public void Merge(MultiRange other)
        {
            this.AddAll(other);
            this.Merge();
        }

        public void AddAll(MultiRange other) => this.Ranges.AddRange(other.Ranges);

        public void Add(MyRange newRange) => Ranges.Add(newRange);

        public IEnumerator<MyRange> GetEnumerator()
        {
            return this.Ranges.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public long len => Ranges.Sum(a => a.Len);
    }

    public class DictMultiRange<T>
    {
        public Dictionary<T, MyRange> Ranges = new();

        public DictMultiRange() { }

        public DictMultiRange(DictMultiRange<T> other)
        {
            foreach (var r in other.Ranges)
            {
                MyRange n = new(r.Value);
                Ranges[r.Key] = n;
            }
        }

        public long len => Ranges.Aggregate(1L, (a, b) => a *= b.Value.Len);
    }

    public class DefaultDictionary<TKey, TValue> : Dictionary<TKey, TValue> where TValue : new()
    {
        public new TValue this[TKey key]
        {
            get
            {
                TValue val;
                if (!TryGetValue(key, out val))
                {
                    val = new TValue();
                    Add(key, val);
                }
                return val;
            }
            set { base[key] = value; }
        }
    }

    public class MaxDictionary<TKey> : Dictionary<TKey, int>
    {
        public new int this[TKey key]
        {
            get
            {
                int val;
                if (!TryGetValue(key, out val))
                {
                    val = int.MaxValue;
                    Add(key, val);
                }
                return val;
            }
            set { base[key] = value; }
        }
    }

    public class MinDictionary<TKey> : Dictionary<TKey, int>
    {
        public new int this[TKey key]
        {
            get
            {
                int val;
                if (!TryGetValue(key, out val))
                {
                    val = int.MinValue;
                    Add(key, val);
                }
                return val;
            }
            set { base[key] = value; }
        }
    }

    public class MaxDictionaryL<TKey> : Dictionary<TKey, long>
    {
        public new long this[TKey key]
        {
            get
            {
                long val;
                if (!TryGetValue(key, out val))
                {
                    val = long.MaxValue;
                    Add(key, val);
                }
                return val;
            }
            set { base[key] = value; }
        }
    }

    public class MinDictionaryL<TKey> : Dictionary<TKey, long>
    {
        public new long this[TKey key]
        {
            get
            {
                long val;
                if (!TryGetValue(key, out val))
                {
                    val = long.MinValue;
                    Add(key, val);
                }
                return val;
            }
            set { base[key] = value; }
        }
    }
}
