using System.Reflection.Metadata.Ecma335;

public class Program
{

    static void Main(string[] args)
    {
        int[] unsortedList = [4,2,7,1,3];
        BubbleSort(unsortedList);
        Console.WriteLine($"\nGreatest Value: {GreatestNumber(unsortedList)}");
    }

   public static void BubbleSort(int[] array)
    {
        int unsorted_until_index = array.Length - 1;
        bool sorted = false;

        while (!sorted)
        {
            sorted = true;
            for (int i = 0; i < unsorted_until_index; i++)
            {
                if (array[i] > array[i + 1])
                {
                    (array[i], array[i + 1]) = (array[i + 1], array[i]);
                    sorted = false;
                }
            }
            unsorted_until_index -= 1;
        }

        foreach(int num in array)
        {
            Console.Write(num + ", ");
        }
    }

//4)
    public static int GreatestNumber(int[] array)
    {
        int greatestValue = array[0];

        for (int i = 1; i < array.Length; i++)
        {
            if(array[i] > greatestValue)
            {
                greatestValue = array[i];
            }
        }

        return greatestValue;
    }    
}

/*
Exercises
1)
N Elements  O(N)    O(log N)    O(N)2
100         100     6           10000
2000        2000    11          4000000

2) 16

3) O(N^2)

*/
