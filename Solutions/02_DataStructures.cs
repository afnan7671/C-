#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPractice.Solutions;

public sealed class LruCache<TKey, TValue> where TKey : notnull
{
    private readonly int capacity;
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> map = new();
    private readonly LinkedList<(TKey Key, TValue Value)> order = new();
    public LruCache(int capacity) { if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity)); this.capacity = capacity; }
    public bool TryGet(TKey key, out TValue value)
    {
        if (!map.TryGetValue(key, out var node)) { value = default!; return false; }
        order.Remove(node); order.AddFirst(node); value = node.Value.Value; return true;
    }
    public void Put(TKey key, TValue value)
    {
        if (map.TryGetValue(key, out var node)) { node.Value = (key, value); order.Remove(node); order.AddFirst(node); return; }
        var added = order.AddFirst((key, value)); map[key] = added;
        if (map.Count > capacity) { var last = order.Last!; map.Remove(last.Value.Key); order.RemoveLast(); }
    }
}

public sealed class MinStack
{
    private readonly Stack<(int Value, int Min)> stack = new();
    public void Push(int x) => stack.Push((x, stack.Count == 0 ? x : Math.Min(x, stack.Peek().Min)));
    public int Pop() => stack.Pop().Value;
    public int Top() => stack.Peek().Value;
    public int GetMin() => stack.Peek().Min;
}

public sealed class MedianStream
{
    private readonly PriorityQueue<int, int> lower = new(Comparer<int>.Create((a,b) => b.CompareTo(a)));
    private readonly PriorityQueue<int, int> upper = new();
    public void Add(int value)
    {
        if (lower.Count == 0 || value <= lower.Peek()) lower.Enqueue(value, value);
        else upper.Enqueue(value, value);
        if (lower.Count > upper.Count + 1) { int x = lower.Dequeue(); upper.Enqueue(x, x); }
        else if (upper.Count > lower.Count) { int x = upper.Dequeue(); lower.Enqueue(x, x); }
    }
    public double Median => lower.Count == 0 ? throw new InvalidOperationException("No values.") :
        lower.Count == upper.Count ? ((long)lower.Peek() + upper.Peek()) / 2.0 : lower.Peek();
}

public sealed class Trie
{
    private sealed class Node { public bool End; public Dictionary<char, Node> Next = new(); }
    private readonly Node root = new();
    public void Insert(string word) { var n = root; foreach (char c in word) { if (!n.Next.ContainsKey(c)) n.Next[c] = new(); n = n.Next[c]; } n.End = true; }
    public bool Search(string word) { var n = Find(word); return n?.End == true; }
    public bool StartsWith(string prefix) => Find(prefix) is not null;
    public IReadOnlyList<string> Suggestions(string prefix, int limit = 10)
    {
        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
        var node = Find(prefix); var result = new List<string>(); if (node is null) return result;
        void Walk(Node cur, string path) { if (result.Count >= limit) return; if (cur.End) result.Add(path); foreach (var p in cur.Next.OrderBy(x => x.Key)) Walk(p.Value, path + p.Key); }
        Walk(node, prefix); return result;
    }
    private Node? Find(string s) { var n = root; foreach (char c in s) { if (!n.Next.TryGetValue(c, out n!)) return null; } return n; }
}

public sealed class DisjointSet
{
    private readonly int[] parent, size;
    public DisjointSet(int n) { if (n < 0) throw new ArgumentOutOfRangeException(nameof(n)); parent = Enumerable.Range(0,n).ToArray(); size = Enumerable.Repeat(1,n).ToArray(); }
    public int Find(int x) { if (x < 0 || x >= parent.Length) throw new ArgumentOutOfRangeException(nameof(x)); return parent[x] == x ? x : parent[x] = Find(parent[x]); }
    public bool Union(int a, int b) { a = Find(a); b = Find(b); if (a == b) return false; if (size[a] < size[b]) (a,b) = (b,a); parent[b] = a; size[a] += size[b]; return true; }
    public int ComponentSize(int x) => size[Find(x)];
}

public sealed class BstNode<T> where T : IComparable<T>
{
    public T Value { get; }
    public BstNode<T>? Left { get; set; }
    public BstNode<T>? Right { get; set; }
    public BstNode(T value) => Value = value;
}
public sealed class BstIterator<T> where T : IComparable<T>
{
    private readonly Stack<BstNode<T>> stack = new();
    public BstIterator(BstNode<T>? root) => PushLeft(root);
    private void PushLeft(BstNode<T>? n) { while (n is not null) { stack.Push(n); n = n.Left; } }
    public bool HasNext => stack.Count > 0;
    public T Next() { if (!HasNext) throw new InvalidOperationException(); var n = stack.Pop(); PushLeft(n.Right); return n.Value; }
}

public sealed class GraphNode
{
    public int Value { get; }
    public List<GraphNode> Neighbors { get; } = new();
    public GraphNode(int value) => Value = value;
}
public static class GraphCloner
{
    public static GraphNode? Clone(GraphNode? start)
    {
        if (start is null) return null;
        var copies = new Dictionary<GraphNode, GraphNode>(ReferenceEqualityComparer.Instance);
        var q = new Queue<GraphNode>(); q.Enqueue(start); copies[start] = new(start.Value);
        while (q.Count > 0) { var cur = q.Dequeue(); foreach (var next in cur.Neighbors) { if (!copies.ContainsKey(next)) { copies[next] = new(next.Value); q.Enqueue(next); } copies[cur].Neighbors.Add(copies[next]); } }
        return copies[start];
    }
}

public static class Frequency
{
    public static IReadOnlyList<int> TopK(int[] values, int k) =>
        values.GroupBy(x => x).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(Math.Max(0,k)).Select(g => g.Key).ToArray();
}

public sealed class CircularDeque<T>
{
    private T?[] data; private int head, count;
    public CircularDeque(int capacity = 4) { if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity)); data = new T[capacity]; }
    public int Count => count;
    public void AddFront(T value) { Ensure(); head = (head - 1 + data.Length) % data.Length; data[head] = value; count++; }
    public void AddBack(T value) { Ensure(); data[(head + count) % data.Length] = value; count++; }
    public T RemoveFront() { if (count == 0) throw new InvalidOperationException(); T value = data[head]!; data[head] = default; head = (head + 1) % data.Length; count--; return value; }
    public T RemoveBack() { if (count == 0) throw new InvalidOperationException(); int i = (head + count - 1) % data.Length; T value = data[i]!; data[i] = default; count--; return value; }
    private void Ensure() { if (count < data.Length) return; var next = new T[data.Length * 2]; for (int i=0;i<count;i++) next[i] = data[(head+i)%data.Length]!; data = next; head = 0; }
}

public sealed class SimpleHashMap<TKey,TValue> where TKey : notnull
{
    private List<KeyValuePair<TKey,TValue>>[] buckets = Create(16);
    private readonly IEqualityComparer<TKey> comparer;
    public SimpleHashMap(IEqualityComparer<TKey>? comparer = null) => this.comparer = comparer ?? EqualityComparer<TKey>.Default;
    private static List<KeyValuePair<TKey,TValue>>[] Create(int n) => Enumerable.Range(0,n).Select(_ => new List<KeyValuePair<TKey,TValue>>()).ToArray();
    private int Index(TKey key) => (comparer.GetHashCode(key) & 0x7fffffff) % buckets.Length;
    public void Set(TKey key,TValue value) { var b=buckets[Index(key)]; int i=b.FindIndex(x=>comparer.Equals(x.Key,key)); if(i>=0)b[i]=new(key,value);else { b.Add(new(key,value)); Count++; } if(Count> buckets.Length*3/4) Resize(); }
    public int Count { get; private set; }
    public bool TryGet(TKey key,out TValue value) { foreach(var p in buckets[Index(key)]) if(comparer.Equals(p.Key,key)){value=p.Value;return true;} value=default!;return false; }
    public bool Remove(TKey key) { var b=buckets[Index(key)]; int i=b.FindIndex(x=>comparer.Equals(x.Key,key)); if(i<0)return false;b.RemoveAt(i);Count--;return true; }
    private void Resize() { var old=buckets;buckets=Create(old.Length*2);Count=0;foreach(var b in old)foreach(var p in b)Set(p.Key,p.Value); }
}
