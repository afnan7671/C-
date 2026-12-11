#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace CSharpPractice.Solutions;

public sealed class AsyncBoundedQueue<T>
{
    private readonly Channel<T> channel;
    public AsyncBoundedQueue(int capacity){if(capacity<1)throw new ArgumentOutOfRangeException(nameof(capacity));channel=Channel.CreateBounded<T>(new BoundedChannelOptions(capacity){FullMode=BoundedChannelFullMode.Wait,SingleReader=false,SingleWriter=false});}
    public ValueTask EnqueueAsync(T item,CancellationToken ct=default)=>channel.Writer.WriteAsync(item,ct);
    public ValueTask<T> DequeueAsync(CancellationToken ct=default)=>channel.Reader.ReadAsync(ct);
    public void Complete(Exception? error=null)=>channel.Writer.TryComplete(error);
}

public static class ConcurrentFileSearch
{
    public static async Task<IReadOnlyList<string>> SearchAsync(IEnumerable<string> files,string phrase,int concurrency=4,CancellationToken ct=default)
    {
        using var gate=new SemaphoreSlim(concurrency);var matches=new ConcurrentBag<string>();
        var tasks=files.Select(async file=>{await gate.WaitAsync(ct);try{await using var s=new StreamReader(file);while(await s.ReadLineAsync(ct) is string line)if(line.Contains(phrase,StringComparison.OrdinalIgnoreCase)){matches.Add(file);break;}}catch(IOException){}finally{gate.Release();}});
        await Task.WhenAll(tasks);return matches.OrderBy(x=>x).ToArray();
    }
}

public static class AsyncRetry
{
    public static async Task<T> RunAsync<T>(Func<CancellationToken,Task<T>> action,int attempts,TimeSpan initialDelay,Func<Exception,bool> retry,CancellationToken ct=default)
    {
        if(attempts<1)throw new ArgumentOutOfRangeException(nameof(attempts));
        for(int i=1;;i++){ct.ThrowIfCancellationRequested();try{return await action(ct);}catch(Exception ex) when(i<attempts&&retry(ex)){double jitter=Random.Shared.NextDouble()*.25+.875;await Task.Delay(TimeSpan.FromMilliseconds(initialDelay.TotalMilliseconds*Math.Pow(2,i-1)*jitter),ct);}}
    }
}

public sealed class TokenBucket
{
    private readonly object gate=new();private readonly double capacity,rate;private double tokens;private DateTime last=DateTime.UtcNow;
    public TokenBucket(double capacity,double tokensPerSecond){if(capacity<=0||tokensPerSecond<=0)throw new ArgumentOutOfRangeException();this.capacity=capacity;rate=tokensPerSecond;tokens=capacity;}
    public bool TryTake(double count=1){if(count<=0||count>capacity)throw new ArgumentOutOfRangeException(nameof(count));lock(gate){var now=DateTime.UtcNow;tokens=Math.Min(capacity,tokens+(now-last).TotalSeconds*rate);last=now;if(tokens<count)return false;tokens-=count;return true;}}
}

public static class SimpleWebCrawler
{
    private static readonly Regex Href=new("href=[\"']([^\"'#]+)[\"']",RegexOptions.IgnoreCase|RegexOptions.Compiled);
    public static async Task<HashSet<Uri>> CrawlAsync(HttpClient client,Uri start,int maxPages,CancellationToken ct=default)
    {
        var visited=new HashSet<Uri>();var q=new Queue<Uri>();q.Enqueue(start);
        while(q.Count>0&&visited.Count<maxPages){var uri=q.Dequeue();if(!visited.Add(uri))continue;string html;try{html=await client.GetStringAsync(uri,ct);}catch(HttpRequestException){continue;}
            foreach(Match m in Href.Matches(html)){if(Uri.TryCreate(uri,m.Groups[1].Value,out var next)&&(next.Scheme=="http"||next.Scheme=="https")&&next.Host==start.Host&&!visited.Contains(next))q.Enqueue(next);}
        }return visited;
    }
}

public static class WaitForGraph
{
    public static bool HasDeadlock(IReadOnlyDictionary<int,IReadOnlyCollection<int>> waits)
    {
        var state=new Dictionary<int,int>();bool Dfs(int u){state[u]=1;if(waits.TryGetValue(u,out var next))foreach(int v in next){if(!state.TryGetValue(v,out int s)){if(Dfs(v))return true;}else if(s==1)return true;}state[u]=2;return false;}
        foreach(int u in waits.Keys)if(!state.ContainsKey(u)&&Dfs(u))return true;return false;
    }
}

public static class MatrixOperations
{
    public static long[,] Multiply(long[,] a,long[,] b,bool parallel=true)
    {
        int rows=a.GetLength(0),inner=a.GetLength(1);if(inner!=b.GetLength(0))throw new ArgumentException("Incompatible dimensions.");int cols=b.GetLength(1);var result=new long[rows,cols];
        Action<int> compute=r=>{for(int c=0;c<cols;c++){long sum=0;for(int k=0;k<inner;k++)sum=checked(sum+a[r,k]*b[k,c]);result[r,c]=sum;}};
        if(parallel)Parallel.For(0,rows,compute);else for(int r=0;r<rows;r++)compute(r);return result;
    }
}

public static class AsyncPipeline
{
    public static async Task RunAsync<T>(IAsyncEnumerable<T> source,Func<T,Task<T>> transform,Func<T,Task> consume,int capacity=32,CancellationToken ct=default)
    {
        var channel=Channel.CreateBounded<T>(capacity);
        var producer=Task.Run(async()=>{try{await foreach(var item in source.WithCancellation(ct))await channel.Writer.WriteAsync(item,ct);}finally{channel.Writer.TryComplete();}},ct);
        var worker=Task.Run(async()=>{await foreach(var item in channel.Reader.ReadAllAsync(ct))await consume(await transform(item));},ct);
        await Task.WhenAll(producer,worker);
    }
}

public sealed class ExpiringCache<TKey,TValue> where TKey:notnull
{
    private readonly ConcurrentDictionary<TKey,(TValue Value,DateTime Expires)> data=new();private readonly TimeSpan ttl;
    public ExpiringCache(TimeSpan ttl){if(ttl<=TimeSpan.Zero)throw new ArgumentOutOfRangeException(nameof(ttl));this.ttl=ttl;}
    public void Set(TKey key,TValue value)=>data[key]=(value,DateTime.UtcNow+ttl);
    public bool TryGet(TKey key,out TValue value){if(data.TryGetValue(key,out var e)){if(e.Expires>DateTime.UtcNow){value=e.Value;return true;}data.TryRemove(key,out _);}value=default!;return false;}
    public void RemoveExpired(){foreach(var p in data)if(p.Value.Expires<=DateTime.UtcNow)data.TryRemove(p.Key,out _);}
}

public sealed class AsyncTaskScheduler : IAsyncDisposable
{
    private readonly CancellationTokenSource stop=new();private readonly ConcurrentDictionary<Guid,(CancellationTokenSource Cts,Task Task)> jobs=new();
    public Guid Schedule(Func<CancellationToken,Task> job,TimeSpan delay)
    {
        var id=Guid.NewGuid();
        var cts=CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
        var completion=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        jobs[id]=(cts,completion.Task);
        _=Run();
        return id;
        async Task Run()
        {
            try{await Task.Delay(delay,cts.Token);await job(cts.Token);completion.TrySetResult(true);}
            catch(OperationCanceledException){completion.TrySetCanceled();}
            catch(Exception ex){completion.TrySetException(ex);}
            finally{jobs.TryRemove(id,out _);cts.Dispose();}
        }
    }
    public bool Cancel(Guid id){return jobs.TryGetValue(id,out var job)&&CancelOne(job.Cts);}
    private static bool CancelOne(CancellationTokenSource cts){try{cts.Cancel();return true;}catch(ObjectDisposedException){return false;}}
    public async ValueTask DisposeAsync(){stop.Cancel();try{await Task.WhenAll(jobs.Values.Select(x=>x.Task));}catch{}stop.Dispose();}
}
