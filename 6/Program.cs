using System.Reflection.Metadata.Ecma335;
using System.Runtime.Serialization.Formatters;

public class Program
{

    static void Main(string[] args)
    {
        int[] unsortedList = [4,2,7,1,3];
        int[] sortedList = InsertionSort(unsortedList);
        foreach(int num in sortedList)
        {
            Console.Write(num + ", ");
        }
      
    }

    public static int[] InsertionSort(int[] array)
    {
        for(int i = 1; i < array.Length; i++)
        {
            
            int temp_value = array[i];
            int position = i - 1;

            while(position >= 0)
            {
                if(array[position] > temp_value)
                {
                    array[position + 1] = array[position];
                    position -= 1;
                }
                else
                {
                    break;
                }
            }
            array[position + 1] = temp_value;
        }
        return array;
    }
 
}

/*
Exercises
1) O(N^2)
2) O(N)
3) O(n^2) - Worse case
best case = O(1)
average is between O(N) an O(N^^2)
4)O(N^2)
add return foundX after "foundX=true;" 

*/
