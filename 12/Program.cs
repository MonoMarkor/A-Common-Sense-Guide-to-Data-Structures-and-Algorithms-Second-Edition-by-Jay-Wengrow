using System.Collections;
using System.Data;
using System.Globalization;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

public class Program
{

    static void Main(string[] args)
    {
        // Console.WriteLine(Max([1,2,3,4]));
        // Console.WriteLine(Fib(7, new Dictionary<int, int>()));
        Console.WriteLine(ShortestPath(3,7,new Dictionary<(int, int), int>()));
    }

    public static int Max(int[] list)
    {
        Console.WriteLine("max");

        if(list.Length == 1)
        {
            return list[0];
        }

        int maxOfRemainder = Max(list[1..list.Length]);

        if (list[0] > maxOfRemainder)
        {
            return list[0];
        }
        else
        {
            return maxOfRemainder;
        }
    }

    public static int Fib(int n, Dictionary<int, int> memo = null)
    {
        Console.WriteLine($"fib of {n}");

        if (n == 0 || n == 1)
        {
            return n;
        }

        if (!memo.ContainsKey(n))
        {
            memo[n] = Fib(n-2, memo) + Fib(n-1, memo);
        }
        return (int)memo[n];
    }

    public static int addUntil100(int[] array)
    {
        if (array.Length == 0)
        {
            return 0;
        }
        int remainderSum = addUntil100(array[1..array.Length]);
        if (array[0] + remainderSum > 100)
        {
            return remainderSum;
        }
        else
        {
            return array[0] + remainderSum;
        }
    }
    
    public static int Golomb(int n, Hashtable memo)
    {
        if (n == 1)
        {
            return 1;
        }
        if (!memo.Contains(n))
        {
            memo[n] = Golomb(n -Golomb(Golomb(n-1, memo), memo), memo);
        }
        return (int)memo[n];
    }

     public static int ShortestPath(int rows, int cols, Dictionary<(int, int), int> memo)
    {
        if(rows == 1 || cols == 1)
        {
            return 1;
        }
        var key = (rows, cols);
        if (!memo.ContainsKey(key))
        {
            memo[key] = ShortestPath(rows -1, cols, memo) + ShortestPath(rows, cols -1, memo);
        }
        return memo[key];
    }
}