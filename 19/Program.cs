using System.Runtime.InteropServices;

public class Program
{

    static void Main(string[] args)
    {
        int[] list = [1,2,3,4,5,6,7,8,9];
        Reverse(list);
        foreach(int i in list)
        {
            Console.WriteLine(i);
        }
    }   

    public static void Reverse(int[] array)
    {
        int leftIndex = 0;
        int rightIndex = array.Length - 1;

        while(leftIndex < rightIndex)
        {
            (array[leftIndex], array[rightIndex]) = (array[rightIndex], array[leftIndex]);
            leftIndex++;
            rightIndex--;
        }
    }

    // 1) O(N^2)
    // 2) O(N)
    //4)// Version Time Complexity Space Complexity
        // Version #1 O(N) O(N)
        // Version #2 O(N) O(1)
        // Version #3 O(N) O(N)
}