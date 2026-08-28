using System.Collections;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

public class Program
{

    static void Main(string[] args)
    {
        string code = "{(var x = {y: [1, 2, 3]})";
        Console.WriteLine(Lint(code));

        string text = "abcde";
        Console.WriteLine(Reverse(text));
    }

    public static string Lint(string text)
    {
        Stack<char> bracketsStack = new Stack<char>();
        Hashtable hashtable = new Hashtable()
        {
            {'{','}'},
            {'(',')'},
            {'[',']'},
        };
        
        foreach(char c in text)
        {
            if (c == '(' || c =='[' || c == '{')
            {
                bracketsStack.Push(c);
            }  
            if (c == ')' || c == ']' || c == '}')
            {
                if (bracketsStack.Count == 0)
                {
                    return $"{c} doesn't have opening brace";
                }
                char opening = bracketsStack.Pop();
                if((char)hashtable[opening] != c)
                {
                    return $"{c} has mismatched opening brace";
                }
            }  
        }

        if(bracketsStack.Count != 0)
        {
            return $"{bracketsStack.Peek()} does not have closing brace"; 
        }

        return "true";
    }

    public static string Reverse(string text)
    {
        Stack<char> stack = new Stack<char>();
        string reverse = "";
        foreach (char c in text)
        {
            stack.Push(c);
        }
        while (stack.Count > 0)
        {
            reverse = reverse + stack.Pop();
        }
        return reverse;
    }
}

/*
Exercises
1) queue
2) 4
3) 3
4) 

*/
