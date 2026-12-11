#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace CSharpPractice.Solutions;

public sealed record Transaction(DateTime At,string Kind,decimal Amount,string Note);
public sealed class BankAccount
{
    private static readonly object Gate=new();
    private readonly List<Transaction> history=new();
    public string Number { get; }
    public decimal Balance { get; private set; }
    public IReadOnlyList<Transaction> History { get { lock(Gate)return history.ToArray(); } }
    public BankAccount(string number,decimal opening=0){if(string.IsNullOrWhiteSpace(number)||opening<0)throw new ArgumentException();Number=number;Balance=opening;}
    public void Deposit(decimal amount,string note="Deposit"){if(amount<=0)throw new ArgumentOutOfRangeException(nameof(amount));lock(Gate){Balance+=amount;history.Add(new(DateTime.UtcNow,"Credit",amount,note));}}
    public void Withdraw(decimal amount,string note="Withdrawal"){if(amount<=0)throw new ArgumentOutOfRangeException(nameof(amount));lock(Gate){if(Balance<amount)throw new InvalidOperationException("Insufficient funds.");Balance-=amount;history.Add(new(DateTime.UtcNow,"Debit",amount,note));}}
    public static void Transfer(BankAccount from,BankAccount to,decimal amount){if(ReferenceEquals(from,to)||amount<=0)throw new ArgumentException();lock(Gate){if(from.Balance<amount)throw new InvalidOperationException("Insufficient funds.");from.Balance-=amount;to.Balance+=amount;from.history.Add(new(DateTime.UtcNow,"TransferOut",amount,to.Number));to.history.Add(new(DateTime.UtcNow,"TransferIn",amount,from.Number));}}
}

public enum VehicleType { Motorcycle,Car,Truck }
public sealed record ParkingSpot(int Floor,int Number,VehicleType? Fits);
public sealed record ParkingTicket(Guid Id,string Plate,ParkingSpot Spot,DateTime Entry);
public sealed class ParkingLot
{
    private readonly List<ParkingSpot> free;
    private readonly Dictionary<Guid,ParkingTicket> active=new();
    public ParkingLot(IEnumerable<ParkingSpot> spots)=>free=spots.ToList();
    public ParkingTicket Park(string plate,VehicleType type){lock(free){var spot=free.FirstOrDefault(s=>s.Fits is null||s.Fits==type);if(spot is null)throw new InvalidOperationException("No compatible spot.");free.Remove(spot);var t=new ParkingTicket(Guid.NewGuid(),plate,spot,DateTime.UtcNow);active.Add(t.Id,t);return t;}}
    public decimal Leave(Guid ticketId,decimal hourlyRate){lock(free){if(!active.Remove(ticketId,out var t))throw new KeyNotFoundException();free.Add(t.Spot);double hours=Math.Max(1,Math.Ceiling((DateTime.UtcNow-t.Entry).TotalHours));return (decimal)hours*hourlyRate;}}
}

public sealed class Library
{
    private readonly HashSet<string> books=new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,string> loans=new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<(string Book,string Member)> reservations=new();
    public void AddBook(string id)=>books.Add(id);
    public bool Borrow(string book,string member){if(!books.Contains(book))throw new KeyNotFoundException("Unknown book.");if(loans.ContainsKey(book)){reservations.Enqueue((book,member));return false;}loans[book]=member;return true;}
    public string? Return(string book){if(!loans.Remove(book))throw new InvalidOperationException("Book is not on loan.");var next=reservations.FirstOrDefault(x=>x.Book==book);if(next.Book is not null){var remaining=reservations.Where(x=>x!=next).ToArray();reservations.Clear();foreach(var x in remaining)reservations.Enqueue(x);loans[book]=next.Member;return next.Member;}return null;}
}

public sealed class InventoryService
{
    private readonly object gate=new();private readonly Dictionary<string,int> stock=new();
    public void SetStock(string sku,int quantity){if(quantity<0)throw new ArgumentOutOfRangeException(nameof(quantity));lock(gate)stock[sku]=quantity;}
    public bool TryReserve(string sku,int quantity){if(quantity<=0)throw new ArgumentOutOfRangeException(nameof(quantity));lock(gate){if(!stock.TryGetValue(sku,out int n)||n<quantity)return false;stock[sku]=n-quantity;return true;}}
    public void Release(string sku,int quantity){if(quantity<=0)throw new ArgumentOutOfRangeException(nameof(quantity));lock(gate)stock[sku]=stock.GetValueOrDefault(sku)+quantity;}
    public int Available(string sku){lock(gate)return stock.GetValueOrDefault(sku);}
}

public interface INotificationSender { void Send(string destination,string message); }
public sealed class NotificationService
{
    private readonly IReadOnlyDictionary<string,INotificationSender> senders;
    public NotificationService(IReadOnlyDictionary<string,INotificationSender> senders)=>this.senders=senders;
    public void Notify(string channel,string to,string message){if(!senders.TryGetValue(channel,out var sender))throw new NotSupportedException(channel);sender.Send(to,message);}
}
public enum LogLevel { Trace,Debug,Information,Warning,Error }
public interface ILogSink { void Write(string line); }
public sealed class Logger
{
    private readonly object gate=new();private readonly List<ILogSink> sinks;public LogLevel Minimum {get;set;}
    public Logger(IEnumerable<ILogSink> sinks,LogLevel minimum=LogLevel.Information){this.sinks=sinks.ToList();Minimum=minimum;}
    public void Log(LogLevel level,string message){if(level<Minimum)return;string line=$"{DateTime.UtcNow:O} [{level}] {message}";lock(gate)foreach(var sink in sinks)sink.Write(line);}
}

public static class ExpressionEvaluator
{
    public static double Evaluate(string expression)
    {
        int p=0;double Expr()=>AddSub();
        double AddSub(){double x=MulDiv();while(true){Skip();if(Take('+'))x+=MulDiv();else if(Take('-'))x-=MulDiv();else return x;}}
        double MulDiv(){double x=Unary();while(true){Skip();if(Take('*'))x*=Unary();else if(Take('/')){double y=Unary();if(y==0)throw new DivideByZeroException();x/=y;}else return x;}}
        double Unary(){Skip();if(Take('+'))return Unary();if(Take('-'))return -Unary();if(Take('(')){double x=Expr();Skip();if(!Take(')'))throw new FormatException("Missing ).");return x;}int start=p;while(p<expression.Length&&(char.IsDigit(expression[p])||expression[p]=='.'))p++;if(start==p||!double.TryParse(expression[start..p],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out double v))throw new FormatException("Expected number.");return v;}
        void Skip(){while(p<expression.Length&&char.IsWhiteSpace(expression[p]))p++;}
        bool Take(char c){if(p<expression.Length&&expression[p]==c){p++;return true;}return false;}
        double result=Expr();Skip();if(p!=expression.Length)throw new FormatException("Unexpected token.");return result;
    }
}

public enum ChessPiece { Empty,King,Queen,Rook,Bishop,Knight,Pawn }
public sealed class ChessBoard
{
    private readonly ChessPiece[,] b=new ChessPiece[8,8];
    public void Set(int row,int col,ChessPiece piece){Check(row,col);b[row,col]=piece;}
    public bool IsBasicMoveValid(int r1,int c1,int r2,int c2)
    {
        Check(r1,c1);Check(r2,c2);if((r1==r2&&c1==c2)||b[r1,c1]==ChessPiece.Empty)return false;
        int dr=r2-r1,dc=c2-c1;bool shape=b[r1,c1] switch{ChessPiece.Knight=>(Math.Abs(dr)==2&&Math.Abs(dc)==1)||(Math.Abs(dr)==1&&Math.Abs(dc)==2),ChessPiece.Rook=>dr==0||dc==0,ChessPiece.Bishop=>Math.Abs(dr)==Math.Abs(dc),ChessPiece.Queen=>dr==0||dc==0||Math.Abs(dr)==Math.Abs(dc),ChessPiece.King=>Math.Abs(dr)<=1&&Math.Abs(dc)<=1,ChessPiece.Pawn=>Math.Abs(dc)==0&&Math.Abs(dr)==1,_=>false};
        if(!shape)return false;if(b[r2,c2]!=ChessPiece.Empty)return false;
        int sr=Math.Sign(dr),sc=Math.Sign(dc);int r=r1+sr,c=c1+sc;while(r!=r2||c!=c2){if(b[r,c]!=ChessPiece.Empty)return false;r+=sr;c+=sc;}return true;
    }
    private static void Check(int r,int c){if(r<0||r>=8||c<0||c>=8)throw new ArgumentOutOfRangeException();}
}

public enum ElevatorDirection { Idle,Up,Down }
public sealed class Elevator
{
    public int Floor {get;private set;} public int Capacity {get;} public ElevatorDirection Direction {get;private set;}
    private readonly SortedSet<int> stops=new();
    public Elevator(int capacity=8){if(capacity<1)throw new ArgumentOutOfRangeException();Capacity=capacity;}
    public void Request(int floor){if(floor<0)throw new ArgumentOutOfRangeException(nameof(floor));stops.Add(floor);Direction=floor>Floor?ElevatorDirection.Up:floor<Floor?ElevatorDirection.Down:ElevatorDirection.Idle;}
    public int? NextStop(){if(stops.Count==0){Direction=ElevatorDirection.Idle;return null;}int next=Direction==ElevatorDirection.Down?stops.Where(x=>x<=Floor).DefaultIfEmpty(stops.Min).Max():stops.Where(x=>x>=Floor).DefaultIfEmpty(stops.Max).Min();Floor=next;stops.Remove(next);Direction=stops.Count==0?ElevatorDirection.Idle:(stops.Min>Floor?ElevatorDirection.Up:ElevatorDirection.Down);return Floor;}
}

public sealed class ExpenseGroup
{
    private readonly Dictionary<string,decimal> balances=new(StringComparer.Ordinal);
    public void AddExpense(string payer,decimal amount,IReadOnlyCollection<string> participants){if(amount<0||participants.Count==0)throw new ArgumentException();decimal share=amount/participants.Count;foreach(string p in participants)balances[p]=balances.GetValueOrDefault(p)-share;balances[payer]=balances.GetValueOrDefault(payer)+amount;}
    public IReadOnlyDictionary<string,decimal> Balances=>balances;
    public List<(string From,string To,decimal Amount)> Settle(){var debtors=new Queue<(string Name,decimal Amount)>(balances.Where(x=>x.Value<-.005m).Select(x=>(Name:x.Key,Amount:-x.Value)));var creditors=new Queue<(string Name,decimal Amount)>(balances.Where(x=>x.Value>.005m).Select(x=>(Name:x.Key,Amount:x.Value)));var result=new List<(string,string,decimal)>();while(debtors.Count>0&&creditors.Count>0){var d=debtors.Dequeue();var c=creditors.Dequeue();decimal x=Math.Min(d.Amount,c.Amount);result.Add((d.Name,c.Name,x));if(d.Amount>x)debtors.Enqueue((d.Name,d.Amount-x));if(c.Amount>x)creditors.Enqueue((c.Name,c.Amount-x));}return result;}
}
