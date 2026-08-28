public class Program
{

    static void Main(string[] args)
    {
        // Console.WriteLine(linear_search([3, 17, 75, 80, 202], 22));
        Console.WriteLine(Binary_search([3, 17, 75, 80, 202], 80));
    }

    public static int? Linear_search(int[] list, int x)
    {
        for (int i = 0; i < list.Length; i++)
        {
            if (x == list[i])
            {
                return i;
            } else if (list[i] > x)
            {
                break;
            }
        }
        return null;
    }

    public static int? Binary_search(int[] list, int x)
    {
        int lower_bound = 0;
        int upper_bound = list.Length - 1;

        while (lower_bound <= upper_bound)
        {
            int midpoint = (lower_bound + upper_bound) / 2;
            int mid_value = list[midpoint];

            // Console.WriteLine("Mid value: " + mid_value);
            // Console.WriteLine("Mid point: " + midpoint);
            // Console.WriteLine("Lower Bound: " + lower_bound);
            // Console.WriteLine("Upper Bound: " + upper_bound);

            if (mid_value == x)
            {
                return midpoint;
            } 
            else if (mid_value < x)
            {
                lower_bound = midpoint + 1;
            }
            else if (mid_value > x)
            {
                upper_bound = midpoint - 1;
            }
        }
        return null;
    }
    
}

/*
Exercises
1)4
2)1
3)16
*/
