using System.Collections;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

public class Program
{

    static void Main(string[] args)
    {
        // Countdown(10);
        // Console.Write(Sum(1, 10));

        object[] array = [
            1,
            2,
            3,
            new object[] { 4, 5, 6 },
            7,
            new object[] { 
                8, 
                new object[] { 
                    9, 10, 11, 
                    new object[] { 12, 13, 14 } 
                } 
            },
            new object[] { 
                15, 16, 17, 18, 19, 
                new object[] { 
                    20, 21, 22, 
                    new object[] { 
                        23, 24, 25, 
                        new object[] { 26, 27, 29 } 
                    }, 
                    30, 31 
                }, 
                32 
            }, 
            33
        ];

        Print(array);

    }

    public static void Countdown(int n)
    {
        if(n <= 0)
        {
            return;
        }
        Console.WriteLine(n);
        n--;
        Countdown(n);
    }

    public static int Sum(int low, int high)
    {
        if (high == low)
        {
            return low;
        }
        return high + Sum(low, high -1);
    }
    
    public static void Print(object[] list)
    {
        foreach( var v in list)
        {
            if (v is object[] subArray)
            {
                Print(subArray);
            }
            else if (v is int)
            {
                Console.WriteLine(v);
            }
        }
    }

}

/*
1) if low > high
2) it will run infinetly because the base case will necer be fullfiled
*/
