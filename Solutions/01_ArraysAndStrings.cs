#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CSharpPractice.Solutions;

public static class ArraysAndStrings
{
    public static List<(int First, int Second)> TwoSumAllPairs(int[] a, int target)
    {
        var result = new List<(int, int)>();
        var seen = new Dictionary<int, List<int>>();
        for (int j = 0; j < a.Length; j++)
        {
            long needLong = (long)target - a[j];
            if (needLong >= int.MinValue && needLong <= int.MaxValue &&
                seen.TryGetValue((int)needLong, out var indexes))
                foreach (int i in indexes) result.Add((i, j));
            if (!seen.TryGetValue(a[j], out var list)) seen[a[j]] = list = new();
            list.Add(j);
        }
        return result;
    }

    public static int[] LongestConsecutiveSequence(int[] values)
    {
        var set = values.ToHashSet();
        int[] best = Array.Empty<int>();
        foreach (int x in set)
        {
            if (x != int.MinValue && set.Contains(x - 1)) continue;
            var run = new List<int>();
            long n = x;
            while (n <= int.MaxValue && set.Contains((int)n)) { run.Add((int)n); n++; }
            if (run.Count > best.Length) best = run.ToArray();
        }
        return best;
    }

    public static IList<IList<int>> ThreeSum(int[] nums)
    {
        Array.Sort(nums);
        var result = new List<IList<int>>();
        for (int i = 0; i < nums.Length - 2; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1]) continue;
            int l = i + 1, r = nums.Length - 1;
            while (l < r)
            {
                long sum = (long)nums[i] + nums[l] + nums[r];
                if (sum == 0)
                {
                    result.Add(new List<int> { nums[i], nums[l], nums[r] });
                    int lv = nums[l], rv = nums[r];
                    while (l < r && nums[l] == lv) l++;
                    while (l < r && nums[r] == rv) r--;
                }
                else if (sum < 0) l++; else r--;
            }
        }
        return result;
    }

    public static int[][] MergeIntervals(int[][] intervals)
    {
        if (intervals.Any(x => x.Length != 2 || x[0] > x[1]))
            throw new ArgumentException("Each interval must be [start,end] with start <= end.");
        var sorted = intervals.OrderBy(x => x[0]).ThenBy(x => x[1]).ToArray();
        var result = new List<int[]>();
        foreach (var current in sorted)
        {
            if (result.Count == 0 || current[0] > result[^1][1])
                result.Add(new[] { current[0], current[1] });
            else result[^1][1] = Math.Max(result[^1][1], current[1]);
        }
        return result.ToArray();
    }

    public static string MinimumWindow(string s, string t)
    {
        if (t.Length == 0 || s.Length < t.Length) return "";
        var need = new Dictionary<char, int>();
        foreach (char c in t) need[c] = need.GetValueOrDefault(c) + 1;
        int missing = t.Length, left = 0, bestStart = 0, bestLength = int.MaxValue;
        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];
            if (need.ContainsKey(c))
            {
                if (need[c] > 0) missing--;
                need[c]--;
            }
            while (missing == 0)
            {
                int len = right - left + 1;
                if (len < bestLength) { bestLength = len; bestStart = left; }
                char d = s[left++];
                if (need.ContainsKey(d) && ++need[d] > 0) missing++;
            }
        }
        return bestLength == int.MaxValue ? "" : s.Substring(bestStart, bestLength);
    }

    public static string LongestPalindrome(string s)
    {
        if (s.Length < 2) return s;
        int start = 0, length = 1;
        void Expand(int l, int r)
        {
            while (l >= 0 && r < s.Length && s[l] == s[r])
            {
                if (r - l + 1 > length) { start = l; length = r - l + 1; }
                l--; r++;
            }
        }
        for (int i = 0; i < s.Length; i++) { Expand(i, i); Expand(i, i + 1); }
        return s.Substring(start, length);
    }

    public static int EditDistance(string a, string b)
    {
        var dp = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) dp[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) dp[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
                dp[i, j] = a[i - 1] == b[j - 1] ? dp[i - 1, j - 1] :
                    1 + Math.Min(dp[i - 1, j - 1], Math.Min(dp[i - 1, j], dp[i, j - 1]));
        return dp[a.Length, b.Length];
    }

    public static IReadOnlyList<string>? WordBreak(string text, ISet<string> dictionary)
    {
        var best = new List<string>?[text.Length + 1];
        best[0] = new();
        for (int i = 0; i < text.Length; i++)
        {
            if (best[i] is null) continue;
            foreach (string word in dictionary)
            {
                if (word.Length > 0 && i + word.Length <= text.Length &&
                    text.AsSpan(i, word.Length).SequenceEqual(word.AsSpan()) && best[i + word.Length] is null)
                {
                    best[i + word.Length] = new(best[i]!); best[i + word.Length]!.Add(word);
                }
            }
        }
        return best[text.Length];
    }

    public static List<List<string>> GroupAnagrams(IEnumerable<string> words) =>
        words.GroupBy(w => new string(w.OrderBy(c => c).ToArray()))
             .Select(g => g.OrderBy(x => x, StringComparer.Ordinal).ToList()).ToList();

    public static void RotateClockwise(int[][] matrix)
    {
        int n = matrix.Length;
        if (matrix.Any(row => row.Length != n)) throw new ArgumentException("Matrix must be square.");
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                (matrix[i][j], matrix[j][i]) = (matrix[j][i], matrix[i][j]);
        foreach (var row in matrix) Array.Reverse(row);
    }
}
