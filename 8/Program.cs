using System.Collections;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

public class Program
{

    static void Main(string[] args)
    {
        // Hashtable menu = new Hashtable();
        // menu.Add("french fries", 0.75);
        // menu.Add("hamburger", 2.5);
        // menu.Add("hot dog", 1.5);
        // menu.Add("soda", 0.6);
        // Console.WriteLine(menu["french fries"]);

        char[] set = [ 'a', 'b', 'c', 'd', 'e', 'f'];
        char[] subset = ['b', 'd', 'f'];
        Console.WriteLine(IsSubset(set, subset));

        int[] list1 = [1,2,3,4,5];
        int[] list2 = [0,2,4,6,8];
        Console.WriteLine(Intersection(list1, list2).ToString());

        char[] duplicateList = [ 'a', 'b', 'c', 'd', 'c', 'e', 'f', 'a'];
        Console.WriteLine($"First Duplicate is: {FirstDuplicate(duplicateList)}");

        string sentence = "the quick brown box jumps over a lazy dog";
        Console.WriteLine($"Missing character: {FindMissingLetter(sentence)}");
        
        string min = "minimum";
        Console.WriteLine($"First Non Duplicate is: {FindFirstNonDuplicated(min)}");
    }

    public static bool IsSubset(char[] list1, char[] list2)
    {
        char[] largerArray;
        char[] smallerArray;
        if(list1.Length > list2.Length)
        {
            largerArray = list1;
            smallerArray = list2;
        }
        else
        {
            largerArray = list2;
            smallerArray = list1;
        }

        Hashtable hashtable = new Hashtable();

        foreach (char c in largerArray)
        {
            hashtable.Add(c, true);
        }

        foreach (char c in smallerArray)
        {
            if (hashtable[c] == null)
            {
                return false;
            }
        } 

        return true;
    }
    public static char FirstDuplicate(char[] list)
    {
        Hashtable hashtable = new Hashtable();

        foreach (char c in list)
        {
            if(hashtable[c] == null)
            {
                hashtable.Add(c, true);
            }
            else
            {
                return c;
            }    
        }

        return ' ';
    }

    public static int[] Intersection(int[] list1, int[] list2)
    {
        int[] largerArray;
        int[] smallerArray;
        Hashtable hashtable = new Hashtable();
        List<int> intersectionList = new List<int>();

        if(list1.Length > list2.Length)
        {
            largerArray = list1;
            smallerArray = list2;
        }
        else
        {
            largerArray = list2;
            smallerArray = list1;
        }

        foreach (int num in largerArray)
        {
            hashtable.Add(num, true);
        }

        foreach (int num in smallerArray)
        {
            if (hashtable[num] != null)
            {
                intersectionList.Add(num);
            }
        } 
        foreach (int num in intersectionList)
        {
            Console.Write($"{num}, " );
        }
        return intersectionList.ToArray();
    }
    
    public static char FindMissingLetter(string s)
    {
        string letters = "abcdefghijklomnopqrstuvwxyz";
        Hashtable hashTable = new Hashtable();
        foreach (char c in s)
        {
            if (hashTable[c] == null)
            {
                hashTable.Add(c, true);
            }
        }
        foreach(char c in letters)
        {
            if (hashTable[c] == null)
            {
                return c;
            }
        }
        return ' ';
    }

    public static char FindFirstNonDuplicated(string s)
    {
        Hashtable hashTable = new Hashtable();
        foreach (char c in s)
        {
            if (hashTable[c] == null)
            {
                hashTable.Add(c, 1);
            }
            else if (hashTable[c] != null)
            {
                int temp = (int)hashTable[c] + 1;
                hashTable[c] = temp;
            }
        }

        foreach (char c in s)
        {
            if ((int)hashTable[c] == 1)
            {
                return c;
            }
        }

        return ' ';
    }
}

/*
Exercises


*/
