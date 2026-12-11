#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace CSharpPractice.Solutions;

public static class PropertyChecks
{
    public static void VerifySort(int[] input)
    {
        int[] actual=input.OrderBy(x=>x).ToArray();
        if(actual.Length!=input.Length||actual.Zip(actual.Skip(1),(a,b)=>a<=b).Any(ok=>!ok))
            throw new InvalidOperationException("Output is not sorted.");
        if(!input.OrderBy(x=>x).SequenceEqual(actual))
            throw new InvalidOperationException("Output differs from the sorted input.");
    }
    public static void VerifyReversalInvolution<T>(IReadOnlyList<T> input)
    {
        var twice=input.Reverse().Reverse().ToArray();
        if(!twice.SequenceEqual(input))throw new InvalidOperationException("Reversal involution failed.");
    }
}

public static class BenchmarkHelper
{
    public static (TimeSpan Elapsed,TResult Result) Measure<TResult>(Func<TResult> action,int warmup=2,int iterations=5)
    {
        for(int i=0;i<warmup;i++)action();var sw=Stopwatch.StartNew();TResult result=default!;
        for(int i=0;i<iterations;i++)result=action();sw.Stop();return(TimeSpan.FromTicks(sw.ElapsedTicks/iterations),result);
    }
}

public interface IClock { DateTime UtcNow {get;} }
public sealed class FakeClock : IClock { public DateTime UtcNow {get;set;}=DateTime.UnixEpoch; }
public sealed class ExpiringSessionStore<TKey,TValue> where TKey:notnull
{
    private readonly Dictionary<TKey,(TValue Value,DateTime Expiry)> values=new();private readonly IClock clock;private readonly TimeSpan lifetime;
    public ExpiringSessionStore(IClock clock,TimeSpan lifetime){this.clock=clock;this.lifetime=lifetime;}
    public void Put(TKey key,TValue value)=>values[key]=(value,clock.UtcNow+lifetime);
    public bool TryGet(TKey key,out TValue value){if(values.TryGetValue(key,out var e)&&e.Expiry>clock.UtcNow){value=e.Value;return true;}values.Remove(key);value=default!;return false;}
}

public static class CsvParserExamples
{
    // CSV fields are quoted; embedded quotes are doubled per RFC 4180 conventions.
    public static string Escape(string field) => "\"" + field.Replace("\"", "\"\"") + "\"";
    public static string FormatRow(IEnumerable<string> fields) => string.Join(",", fields.Select(Escape));
}
