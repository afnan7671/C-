#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CSharpPractice.Solutions;

public sealed record Student(string Id,string Name);
public sealed class StudentResults
{
    private readonly Dictionary<string,(Student Student,List<int> Marks)> data=new();
    public void Add(Student student,IEnumerable<int> marks){var list=marks.ToList();if(list.Count==0||list.Any(x=>x<0||x>100))throw new ArgumentException("Marks must be 0..100.");data[student.Id]=(student,list);}
    public (decimal Average,string Grade) Result(string id){var x=data[id];decimal avg=x.Marks.Average();string grade=avg>=90?"A":avg>=75?"B":avg>=60?"C":avg>=40?"D":"F";return(avg,grade);}
}

public sealed record Appointment(string Doctor,string Patient,DateTime Start,TimeSpan Duration);
public sealed class AppointmentManager
{
    private readonly List<Appointment> bookings=new();
    public void Book(Appointment a){if(a.Duration<=TimeSpan.Zero)throw new ArgumentOutOfRangeException();if(bookings.Any(x=>x.Doctor==a.Doctor&&x.Start<a.Start+a.Duration&&a.Start<x.Start+x.Duration))throw new InvalidOperationException("Doctor already booked.");bookings.Add(a);}
    public bool Cancel(Appointment a)=>bookings.Remove(a);
    public IReadOnlyList<Appointment> ForDoctor(string doctor)=>bookings.Where(x=>x.Doctor==doctor).OrderBy(x=>x.Start).ToArray();
}

public sealed record Job(string Id,string Employer,string Title,bool Open=true);
public sealed class JobPortal
{
    private readonly Dictionary<string,Job> jobs=new();private readonly HashSet<(string Job,string Applicant)> applications=new();
    public void Post(Job job)=>jobs.Add(job.Id,job);
    public bool Apply(string jobId,string applicant){if(!jobs.TryGetValue(jobId,out var job)||!job.Open)throw new InvalidOperationException("Job is unavailable.");return applications.Add((jobId,applicant));}
    public IReadOnlyList<string> Applicants(string jobId)=>applications.Where(x=>x.Job==jobId).Select(x=>x.Applicant).OrderBy(x=>x).ToArray();
}

public sealed record Product(string Sku,string Name,decimal Price,int Stock);
public sealed class OrderEngine
{
    private readonly Dictionary<string,Product> products=new();
    public void AddProduct(Product p)=>products[p.Sku]=p;
    public decimal Checkout(IReadOnlyDictionary<string,int> cart,decimal discountRate=0,decimal taxRate=0)
    {
        if(discountRate<0||discountRate>1||taxRate<0)throw new ArgumentOutOfRangeException();
        foreach(var line in cart){if(line.Value<=0||!products.TryGetValue(line.Key,out var p)||p.Stock<line.Value)throw new InvalidOperationException($"Invalid or unavailable item: {line.Key}");}
        decimal subtotal=cart.Sum(x=>products[x.Key].Price*x.Value);decimal total=decimal.Round(subtotal*(1-discountRate)*(1+taxRate),2,MidpointRounding.AwayFromZero);
        foreach(var line in cart){var p=products[line.Key];products[line.Key]=p with{Stock=p.Stock-line.Value};}return total;
    }
}

public sealed class ExpenseTracker
{
    private readonly List<(DateOnly Date,string Category,decimal Amount,string Note)> entries=new();
    public void Add(DateOnly date,string category,decimal amount,string note=""){if(amount<=0)throw new ArgumentOutOfRangeException(nameof(amount));entries.Add((date,category,amount,note));}
    public decimal Total(DateOnly from,DateOnly to)=>entries.Where(x=>x.Date>=from&&x.Date<=to).Sum(x=>x.Amount);
    public IReadOnlyDictionary<string,decimal> ByCategory(DateOnly from,DateOnly to)=>entries.Where(x=>x.Date>=from&&x.Date<=to).GroupBy(x=>x.Category).ToDictionary(g=>g.Key,g=>g.Sum(x=>x.Amount));
}

public static class FileIntegrityMonitor
{
    public static IReadOnlyDictionary<string,string> Snapshot(string directory)
    {
        using var sha=SHA256.Create();return Directory.EnumerateFiles(directory,"*",SearchOption.AllDirectories).ToDictionary(
            f=>Path.GetRelativePath(directory,f),f=>Convert.ToHexString(sha.ComputeHash(File.ReadAllBytes(f))));
    }
    public static IReadOnlyList<string> Diff(IReadOnlyDictionary<string,string> before,IReadOnlyDictionary<string,string> after)
    {
        var changes=new List<string>();foreach(var p in after)if(!before.TryGetValue(p.Key,out var old))changes.Add($"ADDED {p.Key}");else if(old!=p.Value)changes.Add($"CHANGED {p.Key}");foreach(var p in before)if(!after.ContainsKey(p.Key))changes.Add($"DELETED {p.Key}");return changes;
    }
}

public static class LogAnalyzer
{
    public static IReadOnlyDictionary<string,int> CountByLevel(IEnumerable<string> lines)
    {
        var result=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);foreach(string line in lines){var m=Regex.Match(line,@"\b(TRACE|DEBUG|INFO|INFORMATION|WARN|WARNING|ERROR|FATAL)\b",RegexOptions.IgnoreCase);if(m.Success){string key=m.Value.ToUpperInvariant();result[key]=result.GetValueOrDefault(key)+1;}}return result;
    }
}

public sealed class UrlShortener
{
    private readonly Dictionary<string,Uri> forward=new();private readonly Dictionary<Uri,string> reverse=new();
    private const string Alphabet="0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public string Shorten(Uri url){if(url.Scheme is not ("http" or "https"))throw new ArgumentException("Only HTTP(S) URLs are supported.");if(reverse.TryGetValue(url,out var existing))return existing;long id=forward.Count+1;string code=Encode(id);while(forward.ContainsKey(code)){id++;code=Encode(id);}forward[code]=url;reverse[url]=code;return code;}
    public Uri? Resolve(string code)=>forward.TryGetValue(code,out var uri)?uri:null;
    private static string Encode(long n){var s=new StringBuilder();while(n>0){s.Insert(0,Alphabet[(int)(n%Alphabet.Length)]);n/=Alphabet.Length;}return s.Length==0?"0":s.ToString();}
}

public static class CsvUtility
{
    public static IEnumerable<string[]> Parse(TextReader reader)
    {
        var fields=new List<string>();var field=new StringBuilder();bool quoted=false;
        while(true){int k=reader.Read();if(k<0){if(quoted)throw new FormatException("Unclosed quoted field.");if(field.Length>0||fields.Count>0){fields.Add(field.ToString());yield return fields.ToArray();}yield break;}
            char c=(char)k;if(quoted){if(c=='"'){if(reader.Peek()=='"'){reader.Read();field.Append('"');}else quoted=false;}else field.Append(c);}
            else if(c=='"'&&field.Length==0)quoted=true;
            else if(c==','){fields.Add(field.ToString());field.Clear();}
            else if(c=='\n'){fields.Add(field.ToString());field.Clear();yield return fields.ToArray();fields.Clear();}
            else if(c=='\r'){if(reader.Peek()=='\n')reader.Read();fields.Add(field.ToString());field.Clear();yield return fields.ToArray();fields.Clear();}
            else field.Append(c);
        }
    }
}

// A console entry point can call these domain classes. Persistence and authentication
// are intentionally left to the host application rather than simulated as secure.
