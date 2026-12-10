#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPractice.Solutions;

public static class AlgorithmsAndGraphs
{
    public static (long[] Distance, int[] Previous) Dijkstra(List<(int To,int Weight)>[] graph, int source)
    {
        int n=graph.Length; if(source<0||source>=n)throw new ArgumentOutOfRangeException(nameof(source));
        var d=Enumerable.Repeat(long.MaxValue,n).ToArray(); var prev=Enumerable.Repeat(-1,n).ToArray();
        var pq=new PriorityQueue<int,long>(); d[source]=0;pq.Enqueue(source,0);
        while(pq.TryDequeue(out int u,out long du)) { if(du!=d[u])continue; foreach(var (v,w) in graph[u]) { if(w<0)throw new ArgumentException("Dijkstra requires non-negative weights."); long nd=du+w; if(nd<d[v]){d[v]=nd;prev[v]=u;pq.Enqueue(v,nd);} } }
        return(d,prev);
    }
    public static (long[] Distance,bool HasNegativeCycle) BellmanFord(int n,IReadOnlyList<(int From,int To,int Weight)> edges,int source)
    {
        var d=Enumerable.Repeat(long.MaxValue,n).ToArray();d[source]=0;
        for(int i=0;i<n-1;i++){bool changed=false;foreach(var e in edges)if(d[e.From]!=long.MaxValue&&d[e.From]+e.Weight<d[e.To]){d[e.To]=d[e.From]+e.Weight;changed=true;}if(!changed)break;}
        bool cycle=edges.Any(e=>d[e.From]!=long.MaxValue&&d[e.From]+e.Weight<d[e.To]);
        return(d,cycle);
    }
    public static int[]? TopologicalSort(List<int>[] graph)
    {
        int n=graph.Length;var indeg=new int[n];foreach(var a in graph)foreach(int v in a)indeg[v]++;
        var q=new Queue<int>(Enumerable.Range(0,n).Where(i=>indeg[i]==0));var order=new List<int>();
        while(q.Count>0){int u=q.Dequeue();order.Add(u);foreach(int v in graph[u])if(--indeg[v]==0)q.Enqueue(v);}
        return order.Count==n?order.ToArray():null;
    }
    public static List<(int U,int V)> Bridges(List<int>[] graph)
    {
        int n=graph.Length,time=0;var tin=Enumerable.Repeat(-1,n).ToArray();var low=new int[n];var result=new List<(int,int)>();
        void Dfs(int u,int parent){tin[u]=low[u]=time++;foreach(int v in graph[u]){if(v==parent)continue;if(tin[v]>=0)low[u]=Math.Min(low[u],tin[v]);else{Dfs(v,u);low[u]=Math.Min(low[u],low[v]);if(low[v]>tin[u])result.Add((u,v));}}}
        for(int i=0;i<n;i++)if(tin[i]<0)Dfs(i,-1);return result;
    }
    public static List<List<int>> StronglyConnectedComponents(List<int>[] g)
    {
        int n=g.Length;var seen=new bool[n];var order=new List<int>();
        void Dfs1(int u){seen[u]=true;foreach(int v in g[u])if(!seen[v])Dfs1(v);order.Add(u);}
        for(int i=0;i<n;i++)if(!seen[i])Dfs1(i);
        var rev=Enumerable.Range(0,n).Select(_=>new List<int>()).ToArray();for(int u=0;u<n;u++)foreach(int v in g[u])rev[v].Add(u);
        Array.Fill(seen,false);var result=new List<List<int>>();
        void Dfs2(int u,List<int> c){seen[u]=true;c.Add(u);foreach(int v in rev[u])if(!seen[v])Dfs2(v,c);}
        for(int i=order.Count-1;i>=0;i--){int u=order[i];if(!seen[u]){var c=new List<int>();Dfs2(u,c);result.Add(c);}}return result;
    }
    public static List<(int Row,int Col)>? AStar(bool[,] blocked,(int Row,int Col) start,(int Row,int Col) goal)
    {
        int rows=blocked.GetLength(0),cols=blocked.GetLength(1);
        bool Valid((int r,int c) p)=>p.r>=0&&p.r<rows&&p.c>=0&&p.c<cols&&!blocked[p.r,p.c];
        if(!Valid(start)||!Valid(goal))return null;
        int H((int r,int c) p)=>Math.Abs(p.r-goal.Row)+Math.Abs(p.c-goal.Col);
        var pq=new PriorityQueue<(int r,int c),int>();var g=new Dictionary<(int,int),int>{{start,0}};var parent=new Dictionary<(int,int),(int,int)>();pq.Enqueue(start,H(start));
        var dirs=new[]{(1,0),(-1,0),(0,1),(0,-1)};
        while(pq.TryDequeue(out var p,out _)){if(p==goal){var path=new List<(int,int)>{p};while(parent.TryGetValue(p,out var prev)){p=prev;path.Add(p);}path.Reverse();return path;}
            foreach(var d in dirs){var q=(p.r+d.Item1,p.c+d.Item2);if(!Valid(q))continue;int cost=g[p]+1;if(!g.TryGetValue(q,out int old)||cost<old){g[q]=cost;parent[q]=p;pq.Enqueue(q,cost+H(q));}}}
        return null;
    }
    public static (int Value,List<int> Items) Knapsack(int[] weights,int[] values,int capacity)
    {
        if(weights.Length!=values.Length||capacity<0||weights.Any(w=>w<0))throw new ArgumentException();
        int n=weights.Length;var dp=new int[n+1,capacity+1];
        for(int i=1;i<=n;i++)for(int c=0;c<=capacity;c++){dp[i,c]=dp[i-1,c];if(weights[i-1]<=c)dp[i,c]=Math.Max(dp[i,c],dp[i-1,c-weights[i-1]]+values[i-1]);}
        var chosen=new List<int>();int rem=capacity;for(int i=n;i>0;i--)if(dp[i,rem]!=dp[i-1,rem]){chosen.Add(i-1);rem-=weights[i-1];}
        chosen.Reverse();return(dp[n,capacity],chosen);
    }
    public static int MinimumCoins(int[] coins,int amount)
    {
        var dp=Enumerable.Repeat(amount+1,amount+1).ToArray();dp[0]=0;
        for(int a=1;a<=amount;a++)foreach(int c in coins)if(c>0&&c<=a)dp[a]=Math.Min(dp[a],dp[a-c]+1);
        return dp[amount]>amount?-1:dp[amount];
    }
    public static long CoinCombinationCount(int[] coins,int amount)
    {
        var dp=new long[amount+1];dp[0]=1;foreach(int c in coins.Distinct()){if(c<=0)throw new ArgumentException("Coins must be positive.");for(int a=c;a<=amount;a++)dp[a]+=dp[a-c];}return dp[amount];
    }
    public static List<string[]> NQueens(int n)
    {
        if(n<1)throw new ArgumentOutOfRangeException(nameof(n));var result=new List<string[]>();var board=Enumerable.Range(0,n).Select(_=>new char[n]).ToArray();foreach(var row in board)Array.Fill(row,'.');
        var cols=new bool[n];var d1=new bool[2*n];var d2=new bool[2*n];
        void Place(int r){if(r==n){result.Add(board.Select(x=>new string(x)).ToArray());return;}for(int c=0;c<n;c++){int a=r-c+n,b=r+c;if(cols[c]||d1[a]||d2[b])continue;cols[c]=d1[a]=d2[b]=true;board[r][c]='Q';Place(r+1);board[r][c]='.';cols[c]=d1[a]=d2[b]=false;}}
        Place(0);return result;
    }
    public static bool SolveSudoku(char[,] board)
    {
        if(board.GetLength(0)!=9||board.GetLength(1)!=9)throw new ArgumentException("Board must be 9x9.");
        bool Safe(int r,int c,char v){for(int i=0;i<9;i++)if(board[r,i]==v||board[i,c]==v||board[3*(r/3)+i/3,3*(c/3)+i%3]==v)return false;return true;}
        bool Solve(){for(int r=0;r<9;r++)for(int c=0;c<9;c++)if(board[r,c]=='.'){for(char v='1';v<='9';v++)if(Safe(r,c,v)){board[r,c]=v;if(Solve())return true;board[r,c]='.';}return false;}return true;}
        for(int r=0;r<9;r++)for(int c=0;c<9;c++)if(board[r,c]!='.'&&!SafeGiven(r,c))return false;
        bool SafeGiven(int r,int c){char v=board[r,c];board[r,c]='.';bool ok=Safe(r,c,v);board[r,c]=v;return ok;}
        return Solve();
    }
}
