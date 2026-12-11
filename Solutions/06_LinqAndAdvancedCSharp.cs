#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace CSharpPractice.Solutions;

public static class LinqExamples
{
    public static IEnumerable<(string Department,int Count,decimal Average)> DepartmentReport(IEnumerable<(string Name,string Department,decimal Salary)> employees) =>
        employees.GroupBy(x=>x.Department).Select(g=>(g.Key,g.Count(),g.Average(x=>x.Salary))).OrderBy(x=>x.Key);
}
public static class EnumerableExtensions
{
    public static IEnumerable<List<T>> Batch<T>(this IEnumerable<T> source,int size)
    {
        if(size<1)throw new ArgumentOutOfRangeException(nameof(size));var batch=new List<T>(size);
        foreach(var item in source){batch.Add(item);if(batch.Count==size){yield return batch;batch=new List<T>(size);}}
        if(batch.Count>0)yield return batch;
    }
    public static IEnumerable<T> DistinctByKey<T,TKey>(this IEnumerable<T> source,Func<T,TKey> key) where TKey:notnull =>
        source.GroupBy(key).Select(g=>g.First());
}
public interface IRepository<T,TKey> where TKey:notnull { T? Get(TKey id);void Add(T entity);bool Remove(TKey id);IReadOnlyList<T> All(); }
public sealed class InMemoryRepository<T,TKey> : IRepository<T,TKey> where TKey:notnull
{
    private readonly Dictionary<TKey,T> items=new();private readonly Func<T,TKey> keyOf;
    public InMemoryRepository(Func<T,TKey> keyOf)=>this.keyOf=keyOf;
    public T? Get(TKey id)=>items.TryGetValue(id,out var value)?value:default;
    public void Add(T entity)=>items[keyOf(entity)]=entity;
    public bool Remove(TKey id)=>items.Remove(id);
    public IReadOnlyList<T> All()=>items.Values.ToArray();
}
public static class ReflectionMapper
{
    public static TTarget Map<TSource,TTarget>(TSource source) where TTarget:new()
    {
        var target=new TTarget();var targetProps=typeof(TTarget).GetProperties(BindingFlags.Public|BindingFlags.Instance).Where(p=>p.CanWrite).ToDictionary(p=>p.Name);
        foreach(var sp in typeof(TSource).GetProperties(BindingFlags.Public|BindingFlags.Instance).Where(p=>p.CanRead))
            if(targetProps.TryGetValue(sp.Name,out var tp)&&tp.PropertyType.IsAssignableFrom(sp.PropertyType))tp.SetValue(target,sp.GetValue(source));
        return target;
    }
}
[AttributeUsage(AttributeTargets.Property)]
public sealed class RequiredTextAttribute : Attribute { public int MinLength {get;init;}=1; }
public static class AttributeValidator
{
    public static IReadOnlyList<string> Validate(object value)
    {
        var errors=new List<string>();foreach(var p in value.GetType().GetProperties())
        {
            var rule=p.GetCustomAttribute<RequiredTextAttribute>();if(rule is null)continue;
            var s=p.GetValue(value) as string;if(string.IsNullOrWhiteSpace(s)||s.Length<rule.MinLength)errors.Add($"{p.Name} is required and must have at least {rule.MinLength} characters.");
        }return errors;
    }
}
public static class JsonRoundTrip
{
    public static string Serialize<T>(T value)=>JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true});
    public static T? Deserialize<T>(string json)=>JsonSerializer.Deserialize<T>(json);
}
public static class DynamicPredicate
{
    public static Expression<Func<T,bool>> GreaterThan<T,TValue>(Expression<Func<T,TValue>> selector,TValue threshold) where TValue:IComparable<TValue>
    {
        var parameter=selector.Parameters[0];var body=Expression.GreaterThan(selector.Body,Expression.Constant(threshold,typeof(TValue)));
        return Expression.Lambda<Func<T,bool>>(body,parameter);
    }
}
public sealed class ResourceManager : IDisposable, IAsyncDisposable
{
    private readonly List<IDisposable> sync=new();
    private readonly List<IAsyncDisposable> async=new();
    private bool disposed;
    public void Own(IDisposable resource){ObjectDisposedException.ThrowIf(disposed,this);sync.Add(resource);}
    public void Own(IAsyncDisposable resource){ObjectDisposedException.ThrowIf(disposed,this);async.Add(resource);}
    public void Dispose()
    {
        if(disposed)return;disposed=true;
        for(int i=sync.Count-1;i>=0;i--)sync[i].Dispose();
        sync.Clear();
    }
    public async ValueTask DisposeAsync()
    {
        if(disposed)return;disposed=true;
        for(int i=async.Count-1;i>=0;i--)await async[i].DisposeAsync();
        for(int i=sync.Count-1;i>=0;i--)sync[i].Dispose();
        async.Clear();sync.Clear();
    }
}
public sealed class EventBus
{
    private readonly Dictionary<Type,List<Delegate>> handlers=new();
    public void Subscribe<T>(Func<T,Task> handler){if(!handlers.TryGetValue(typeof(T),out var list))handlers[typeof(T)]=list=new();list.Add(handler);}
    public void Unsubscribe<T>(Func<T,Task> handler){if(handlers.TryGetValue(typeof(T),out var list))list.Remove(handler);}
    public async Task PublishAsync<T>(T message){if(!handlers.TryGetValue(typeof(T),out var list))return;foreach(var h in list.Cast<Func<T,Task>>().ToArray())await h(message);}
}
public interface IPlugin { string Name {get;} void Initialize(); }
public static class PluginLoader
{
    public static IReadOnlyList<IPlugin> Load(string directory)
    {
        var plugins=new List<IPlugin>();foreach(string file in System.IO.Directory.EnumerateFiles(directory,"*.dll"))
        {
            var assembly=Assembly.LoadFrom(file);foreach(var type in assembly.GetTypes().Where(t=>!t.IsAbstract&&typeof(IPlugin).IsAssignableFrom(t)))
                if(Activator.CreateInstance(type) is IPlugin plugin){plugin.Initialize();plugins.Add(plugin);}
        }return plugins;
    }
}
