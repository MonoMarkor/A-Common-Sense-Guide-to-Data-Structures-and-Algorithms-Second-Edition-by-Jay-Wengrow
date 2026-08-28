using System.Reflection.Metadata.Ecma335;

public class Program
{

    static void Main(string[] args)
    {
        int[] unsortedList = [4,2,7,1,3];
        int[] sortedList = SelectionSort(unsortedList);
        foreach(int num in sortedList)
        {
            Console.Write(num + ", ");
        }
      
    }

    public static int[] SelectionSort(int[] array)
    {
        for(int i = 0; i < array.Length -1; i++)
        {
            int lowestNumberIndex = i;
            for(int j = i + 1; j < array.Length; j++)
            {
                if(array[j] < array[lowestNumberIndex])
                {
                    lowestNumberIndex = j;
                }
            }
            if(lowestNumberIndex != i)
            {
                (array[i], array[lowestNumberIndex]) = (array[lowestNumberIndex], array[i]);
            }
        }
        return array;
    }
 
}

/*
Exercises
1) O(N)
2) O(N^2)
3) O(N)
4) O(N)
5) O(N^2)
*/
