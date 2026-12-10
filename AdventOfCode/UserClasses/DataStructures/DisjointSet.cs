using MathNet.Numerics;

using Newtonsoft.Json.Converters;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.UserClasses.DataStructures
{
    /// <summary>
    /// An implementation of the Union-Find/Disjoint set data structure. As implemented values must be unique
    /// </summary>
    /// <typeparam name="T">The Type of the data being stored</typeparam>
    public class DisjointSet<T>
    {
        

        private Dictionary<T, DisjointSetNode<T>> items = new();

        public bool MakeSet(T item)
        {
            if (items.ContainsKey(item)) return false;
            var tmp = new DisjointSetNode<T>();
            tmp.Value = item;
            items.Add(item, tmp);
            return true;
        }

        public DisjointSetNode<T> Find(T x)
        {
            DisjointSetNode<T> item;
            if (!items.TryGetValue(x, out item)) return null;
            if (item.Parent == null) return item;
            return (Find(item.Parent.Value));
        }

        public void Union(T x, T y)
        {
            var nX = Find(x);
            var nY = Find(y);

            if (nX == null || nY == null) return;

            if (nX.Value.Equals(nY.Value)) return;

            if (nX.Rank < nY.Rank) (nX, nY) = (nY, nX);

            nY.Parent = nX;
            if (nX.Rank == nY.Rank) nX.Rank++;
        }

        public bool IsSameSet(T x, T y)
        {
            var nX = Find(x);
            var nY = Find(y);

            if (nX == null || nY == null) return false;

            return nX.Value.Equals(nY.Value);
        }

    }

    public class DisjointSetNode<T>
    {
        public T Value { get; internal set; }
        public int Rank { get; internal set; } = 0;
        public DisjointSetNode<T> Parent { get; internal set; } = null;
    }
}
