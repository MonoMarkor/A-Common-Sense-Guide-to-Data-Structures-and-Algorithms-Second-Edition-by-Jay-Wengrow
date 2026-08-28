using System.Collections;
using System.Globalization;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

public class Program
{

    static void Main(string[] args)
    {
        // int[] list = [1, 2, 3, 4, 5];
        // DoubleArray(list);
        // Console.WriteLine(string.Join(", ", list));
        // Console.WriteLine(string.Join(", ", Sum(list)));
        // Console.WriteLine(Factorial(4));
        // Console.WriteLine(Factorial2(4));
        // Console.WriteLine(Reverse("abcde"));
        // Console.WriteLine(CountX("axbxcxdxe"));
        // Console.WriteLine(NumberOfPaths(4));
        // string text = "abcde";
        // List<string> anagrams = AnagramsOf(text);
        // string[] anagramsList = anagrams.ToArray();
        // Console.WriteLine(string.Join("\n", anagramsList));
        // string[] words = ["ab", "c", "def", "ghij"];
        // Console.WriteLine(NumberOfCharacters(words));
        // int[] evenList = ReturnEven([1,2,3,4,5,6,7,8,9]).ToArray();
        // Console.WriteLine(string.Join(", ", evenList));
        // Console.WriteLine(TriangleNumber(8));
        // Console.WriteLine(TriangleNumber2(7));
        // Console.WriteLine(FindIndexOfX("abcdefghijklmnopqrstuvwxyz"));
        Console.WriteLine(ShortestPath(3,7));
    }

    public static void DoubleArray(int[] array, int index = 0)
    {
        if(index >= array.Length)
        {
            return;
        }

        array[index] *= 2; 
        DoubleArray(array, index + 1);
    }
    
    public static int Factorial(int num)
    {
        if (num == 1)
        {
            return 1;
        }
        else
        {
            return num * Factorial( num - 1 );
        }
    }

    public static int Factorial2 (int num, int i = 1, int product = 1)
    {
        if (i > num)
        {
            return product;
        }
        else
        {
            return Factorial2(num, i+1, product*i);
        }
    }

    public static int Sum(int[] array)
    {
        if (array.Length == 1)
        {
            return array[0];
        }
        return array[0] + Sum(array[1..array.Length]);
    }

    public static string Reverse(string text)
    {
        if(text.Length == 1)
        {
            return text[0].ToString();
        }
        return Reverse(text[1..text.Length]) + text[0].ToString();
    }

    public static int CountX(string text)
    {
        // if(text.Length == 1)
        // {
        //     if (text[0] == 'x')
        //     {
        //         return 1;
        //     }
        //     else
        //     {
        //         return 0;
        //     }
        // }
        if (text == "")
        {
            return 0;
        }
        if (text[0] == 'x')
        {
            return 1 + CountX(text[1..text.Length]);
        }
        else
        {
            return CountX(text[1..text.Length]);
        }
    }

    public static int NumberOfPaths(int steps)
    {
        if(steps < 0)
        {
            return 0;
        }
        if(steps == 0 || steps == 1)
        {
            return 1;
        }
        return NumberOfPaths(steps - 1) + NumberOfPaths(steps - 2) + NumberOfPaths(steps - 3);
    }

    public static List<string> AnagramsOf(string text)
    {
        if(text.Length == 1)
        {
            return new List<string>(){text[0].ToString()};
        }

        List<string> collection = new List<string>();

        List<string> substringAnagrams = AnagramsOf(text[1..text.Length]);

        foreach (string subString in substringAnagrams)
        {
            for(int i = 0; i <= subString.Length; i++)
            {
                string copy = new string(subString);
                collection.Add(copy.Insert(i, text[0].ToString()));
            }
        }

        return collection;
    }

    public static int NumberOfCharacters(string[] list)
    {
        if (list.Length == 0)
        {
            return 0;
        }
        return list[0].Length + NumberOfCharacters(list[1..list.Length]);
    }

    public static List<int> ReturnEven(int[] numbers)
    {
        if (numbers.Length == 0)
        {
            return new List<int>();
        }
        if(numbers[0] % 2 == 0)
        {
            List<int> evenList =new List<int>(){numbers[0]};
            foreach(int i in ReturnEven(numbers[1..numbers.Length]))
            {
                evenList.Add(i);
            }
            return evenList;
        }
        else
        {
            List<int> evenList = new List<int>(){};
            foreach(int i in ReturnEven(numbers[1..numbers.Length]))
            {
                evenList.Add(i);
            }
            return evenList;
        }
    }

    public static int TriangleNumber(int n, int current = 1)
    {
        if( n <= current)
        {
            return  current;
        }
        return current + TriangleNumber(n, current + 1);
    }
    public static int TriangleNumber2(int n)
    {
        if (n == 1)
        {
            return n;
        }
        return n + TriangleNumber(n -1);
    }

    public static int FindIndexOfX(string text)
    {
        if(text[0] == 'x')
        {
            return 0;
        }
        else
        {
            return 1 + FindIndexOfX(text[1..text.Length]);
        }
    }

    public static int ShortestPath(int rows, int cols)
    {
        if(rows == 1 || cols == 1)
        {
            return 1;
        }
        return ShortestPath(rows -1, cols) + ShortestPath(rows, cols -1);
    }
}