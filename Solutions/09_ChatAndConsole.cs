#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpPractice.Solutions;

public sealed class TcpChatServer
{
    private sealed class Client
    {
        public TcpClient Tcp { get; }
        public StreamWriter Writer { get; }
        public SemaphoreSlim WriteLock { get; }=new(1,1);
        public Client(TcpClient tcp)
        {
            Tcp=tcp;
            Writer=new StreamWriter(tcp.GetStream(),leaveOpen:true){AutoFlush=true};
        }
    }
    private readonly ConcurrentDictionary<Guid,Client> clients=new();

    public async Task RunAsync(IPAddress address,int port,CancellationToken cancellationToken)
    {
        var listener=new TcpListener(address,port);
        listener.Start();
        using var stopRegistration=cancellationToken.Register(()=>listener.Stop());
        var handlers=new List<Task>();
        try
        {
            while(!cancellationToken.IsCancellationRequested)
            {
                TcpClient tcp;
                try{tcp=await listener.AcceptTcpClientAsync(cancellationToken);}
                catch(OperationCanceledException){break;}
                catch(SocketException) when(cancellationToken.IsCancellationRequested){break;}
                var id=Guid.NewGuid();
                var client=new Client(tcp);
                clients[id]=client;
                handlers.Add(HandleClientAsync(id,client,cancellationToken));
            }
        }
        finally
        {
            listener.Stop();
            foreach(var client in clients.Values)client.Tcp.Close();
            try{await Task.WhenAll(handlers);}catch(OperationCanceledException){}
        }
    }

    private async Task HandleClientAsync(Guid id,Client client,CancellationToken ct)
    {
        try
        {
            using(client.Tcp)
            using(var reader=new StreamReader(client.Tcp.GetStream(),leaveOpen:true))
            {
                await BroadcastAsync($"Client {id} joined.",id,ct);
                while(!ct.IsCancellationRequested && await reader.ReadLineAsync(ct) is string line)
                    await BroadcastAsync($"{id}: {line}",id,ct);
            }
        }
        catch(IOException){}
        catch(ObjectDisposedException){}
        finally
        {
            clients.TryRemove(id,out _);
            client.Writer.Dispose();
            client.WriteLock.Dispose();
            await BroadcastAsync($"Client {id} left.",id,CancellationToken.None);
        }
    }

    private async Task BroadcastAsync(string message,Guid sender,CancellationToken ct)
    {
        foreach(var pair in clients)
        {
            if(pair.Key==sender)continue;
            var client=pair.Value;
            try
            {
                await client.WriteLock.WaitAsync(ct);
                try{await client.Writer.WriteLineAsync(message.AsMemory(),ct);}
                finally{client.WriteLock.Release();}
            }
            catch(IOException){client.Tcp.Close();}
            catch(ObjectDisposedException){}
        }
    }
}

public static class ConsoleBankingApp
{
    public static void Run(BankAccount account,TextReader input,TextWriter output)
    {
        output.WriteLine($"Account {account.Number}. Commands: balance, deposit <amount>, withdraw <amount>, exit");
        while(true)
        {
            output.Write("> ");
            string? line=input.ReadLine();
            if(line is null)break;
            string[] parts=line.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            if(parts.Length==0)continue;
            try
            {
                switch(parts[0].ToLowerInvariant())
                {
                    case "balance":
                        output.WriteLine(account.Balance.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture));
                        break;
                    case "deposit" when parts.Length==2:
                        account.Deposit(decimal.Parse(parts[1],System.Globalization.CultureInfo.InvariantCulture));
                        output.WriteLine("Deposit completed.");
                        break;
                    case "withdraw" when parts.Length==2:
                        account.Withdraw(decimal.Parse(parts[1],System.Globalization.CultureInfo.InvariantCulture));
                        output.WriteLine("Withdrawal completed.");
                        break;
                    case "exit": return;
                    default: output.WriteLine("Invalid command."); break;
                }
            }
            catch(Exception ex) when(ex is FormatException or ArgumentException or InvalidOperationException)
            {
                output.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
