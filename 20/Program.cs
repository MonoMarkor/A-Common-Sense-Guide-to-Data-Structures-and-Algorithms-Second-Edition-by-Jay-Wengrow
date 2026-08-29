using System.Collections;
using System.Runtime.InteropServices;

public class Program
{

    static void Main(string[] args)
    {
         Hashtable[] basketball_players = new Hashtable[]
        {
            new Hashtable { ["first_name"] = "Jill", ["last_name"] = "Huang", ["team"] = "Gators" },
            new Hashtable { ["first_name"] = "Janko", ["last_name"] = "Barton", ["team"] = "Sharks" },
            new Hashtable { ["first_name"] = "Wanda", ["last_name"] = "Vakulskas", ["team"] = "Sharks" },
            new Hashtable { ["first_name"] = "Jill", ["last_name"] = "Moloney", ["team"] = "Gators" },
            new Hashtable { ["first_name"] = "Luuk", ["last_name"] = "Watkins", ["team"] = "Gators" }
        };

        Hashtable[] football_players = new Hashtable[]
        {
            new Hashtable { ["first_name"] = "Hanzla", ["last_name"] = "Radosti", ["team"] = "32ers" },
            new Hashtable { ["first_name"] = "Tina", ["last_name"] = "Watkins", ["team"] = "Barleycorns" },
            new Hashtable { ["first_name"] = "Alex", ["last_name"] = "Patel", ["team"] = "32ers" },
            new Hashtable { ["first_name"] = "Jill", ["last_name"] = "Huang", ["team"] = "Barleycorns" },
            new Hashtable { ["first_name"] = "Wanda", ["last_name"] = "Vakulskas", ["team"] = "Barleycorns" }
        };

        // string[] polyAthletes = GetPolyAthletes(football_players, basketball_players);
        // foreach(string s in polyAthletes)
        // {
        //     Console.WriteLine(s);
        // }

        int[] numsList_1 = [2, 3, 0, 6, 1, 5];
        int[] numsList_2 = [8, 2, 3, 9, 4, 7, 5, 0, 6];

        // Console.WriteLine(ReturnMissingNumber(numsList_1));
        // Console.WriteLine(ReturnMissingNumber(numsList_2));

        int[] stockPrices = [10, 7, 5, 8, 11, 2, 6];
        // Console.WriteLine(BestSingleExchange(stockPrices));

        int[] numList_3 = [5, -10, -6, 9, 4];
        // Console.WriteLine(GreatestProduct(numList_3));

        double[] temperatureList = [98.6, 98.0, 97.1, 99.0, 98.9, 97.8, 98.5, 98.2, 98.0, 97.1];
        // double[] sortedTemperatureList = SortBodyTemperatures(temperatureList);
        // foreach(double num in sortedTemperatureList)
        // {
            // Console.WriteLine(num);
        // }

        int[] numList_4 = [19, 13, 15, 12, 18, 14, 17, 11];
        Console.WriteLine(GreatestSequence(numList_4));
        int[] numList_5 = [10, 5, 12, 3, 55, 30, 4, 11, 2];
        Console.WriteLine(GreatestSequence(numList_5));
        int[] numList_6 = [10, 9, 8, 7, 6, 5, 4, 3 , 2, 1];
        Console.WriteLine(GreatestSequence(numList_6));
        
    }   

    public static string[] GetPolyAthletes(Hashtable[] footballPlayers, Hashtable[] basketballPlayers)
    {
        Dictionary<string, bool> footballersList = new Dictionary<string, bool>();
        List<string> polyAthletes = new List<string>();

        foreach (Hashtable dict in footballPlayers)
        {
            footballersList[dict["first_name"] + " " + dict["last_name"]] = true;
        }

        foreach (Hashtable dict in basketballPlayers)
        {
            if(footballersList.ContainsKey(dict["first_name"] + " " + dict["last_name"]))
            {
                polyAthletes.Add(dict["first_name"] + " " + dict["last_name"]);
            }
        }

        return polyAthletes.ToArray();
    }

    public static int ReturnMissingNumber(int[] list)
    {
        Dictionary<int, bool> allNums = new Dictionary<int, bool>();
        foreach(int num in list)
        {
            allNums[num] = true;
        }

        for (int i = 0; i < list.Length; i++)
        {
            if (!allNums.ContainsKey(i))
            {
                return i;
            }
        }

        return 404;
    }

    public static int BestSingleExchange(int[] history)
    {
        int buy = history[0];
        int greatestProfit = 0;

        foreach (int price in history)
        {
            int potentialProfit = price - buy;

            if (price < buy)
            {
                buy = price;
            }
            
            if(potentialProfit > greatestProfit)
            {
                greatestProfit = potentialProfit;
            }
        }

        return greatestProfit;
    }

    public static int GreatestProduct(int[] list)
    {
        int greatestProduct = -111110;

        for (int i = 0; i < list.Length - 1; i++)
        {
            int product = list[i] * list[i + 1];
            if (product > greatestProduct)
            {
                greatestProduct = product;
            }
        }

        return greatestProduct;
    }

    public static double[] SortBodyTemperatures(double[] list)
    {
        double[] sortedList= new double[list.Length];
        Dictionary<double, int> temperatureDict = new Dictionary<double, int>();
        
        foreach(double num in list)
        {
            if (temperatureDict.ContainsKey(num))
            {
                temperatureDict[num] += 1;
            }
            else
            {
                temperatureDict[num] = 1;
            }
        }

        int index = 0;
        for(int d = 970; d <= 990; d ++)
        {
            if (temperatureDict.ContainsKey((double)d/10))
            {
                for (int i = 0; i < temperatureDict[(double)d/10]; i++)
                {
                    sortedList[index] = (double)d/10;
                    index++;
                }
            }
        }

        return sortedList;
    }

    class Node
    {
        public int value;
        public Node? prev;
        public Node? next;

        public Node(int value)
        {
            this.value = value;
        }
    }

    public static int GreatestSequence(int[] list)
    {
        Dictionary<int, Node> sequenceCountList = new Dictionary<int, Node>();

        foreach(int num in list)
        {
            if (!sequenceCountList.ContainsKey(num)){
                sequenceCountList[num] = new Node(num);
                if (sequenceCountList.ContainsKey(num + 1))
                {
                    sequenceCountList[num].next = sequenceCountList[num + 1];
                    sequenceCountList[num + 1].prev = sequenceCountList[num];
                }
                if (sequenceCountList.ContainsKey(num - 1))
                {
                    sequenceCountList[num].prev = sequenceCountList[num - 1];
                    sequenceCountList[num - 1].next = sequenceCountList[num];
                }
            }
        }

        int greatestSequenceCount = 0;
        foreach(KeyValuePair<int, Node> node in sequenceCountList)
        {
            Node currentNode = node.Value;
            int currentSequnceCount = 1;
            if (currentNode.prev == null)
            {
                while(currentNode.next != null)
                {
                    currentNode = currentNode.next;
                    currentSequnceCount++;
                }
            }

            if(currentSequnceCount > greatestSequenceCount)
            {
                greatestSequenceCount = currentSequnceCount;
            }
        }

        return greatestSequenceCount;
    }
}