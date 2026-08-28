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
       SortableArray array = new SortableArray([0,5,2,1,6,3]);
    //    array.Quicksort(0, array.array.Length - 1);
    //    Console.WriteLine(array.Quickselect(1, 0, array.array.Length - 1));
    //    Console.WriteLine(array.GreatestProductOf3());
        // SortableArray array = new SortableArray([3,2,4,1,0]);
        // Console.WriteLine(array.FindMissingNumber());
        // SortableArray array = new SortableArray([9, 3, 2, 5, 6, 7, 1, 0, 4]);
        // Console.WriteLine(array.FindMissingNumber());
        // Console.WriteLine(array.GreatesNumber1());
        // Console.WriteLine(array.GreatesNumber2());
        Console.WriteLine(array.GreatesNumber3());
        foreach( int i in array.array)
        {
            Console.Write($"{i}, ");
        }
    }

    public class SortableArray
    {
        public int[] array;

        public SortableArray(int[] list)
        {
            array = list;
        }

        public int Partition(int left_pointer, int right_pointer)
        {
            int pivot_index = right_pointer;

            int pivot = array[right_pointer];
            right_pointer--;

            while (true)
            {
                while (array[left_pointer] < pivot)
                {
                    left_pointer++;
                }
                while (array[right_pointer] > pivot && right_pointer > 0)
                {
                    right_pointer--;
                }

                if (left_pointer >= right_pointer)
                {
                    break;
                }
                else
                {
                    (array[left_pointer], array[right_pointer]) = (array[right_pointer], array[left_pointer]);
                    left_pointer++;
                }
            }
            (array[left_pointer], array[pivot_index]) = (array[pivot_index], array[left_pointer]);

            return left_pointer;
        }

        public void Quicksort(int left_index, int right_index)
        {
            if (left_index >= right_index)
            {
                return;
            }
            
            int pivot_index = Partition(left_index, right_index);

            Quicksort(left_index, pivot_index - 1);
            Quicksort(pivot_index + 1, right_index);
        }

        public int Quickselect(int kth_lowest_value, int left_index, int right_index)
        {
            if (left_index >= right_index)
            {
                return array[left_index];
            }
            
            int pivot_index = Partition(left_index, right_index);

            if (kth_lowest_value < pivot_index)
            {
                return Quickselect(kth_lowest_value, left_index, pivot_index -1);
            }
            else if (kth_lowest_value > pivot_index)
            {
                return Quickselect(kth_lowest_value, pivot_index + 1, right_index);
            }
            return array[pivot_index];
        }

        public int GreatestProductOf3()
        {
            Quicksort(0, array.Length -1);
            // int firstGreatestNum = Quickselect(array.Length -1, 0, array.Length -1);
            // int secondGreatestNum = Quickselect(array.Length -2, 0, array.Length -1);
            // int thirdGreatestNum = Quickselect(array.Length -3, 0, array.Length -1);
            int firstGreatestNum = array[array.Length -1];
            int secondGreatestNum = array[array.Length -2];
            int thirdGreatestNum = array[array.Length -3];
            return firstGreatestNum * secondGreatestNum * thirdGreatestNum;
        }

        public int FindMissingNumber()
        {
            Quicksort(0, array.Length -1);
            for (int i = 0; i < array.Length; i++)
            {
                if (i != array[i])
                {
                    return i;
                }
            }
            return array.Length;
        }

        public int GreatesNumber1()
        {
            int greatest = array[0];
            foreach (int i in array)
            {
                if(i > greatest)
                {
                    greatest = i;
                }
            }
            return greatest;
        }

        public int GreatesNumber2()
        {
            return Quickselect(array.Length -1, 0, array.Length -1);
        }

        public int GreatesNumber3()
        {
            for (int i = 0; i < array.Length; i++)
            {
                bool isGreatest = true;
                for (int j = 0; j < array.Length; j++)
                {
                    if(array[j] > array[i])
                    {
                        isGreatest = false;
                    }
                }
                if (isGreatest)
                {
                    return array[i];
                }
            }
            return 0;
        }
    }
   
}