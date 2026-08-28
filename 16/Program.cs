using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

public class Program
{

    static void Main(string[] args)
    {
       Heap sampleHeap = new Heap([100, 88, 25, 87, 16, 8, 12, 86, 50, 2, 15, 3]);
       Console.WriteLine($"Initial Count: {sampleHeap.data.Count()}");
    //    sampleHeap.Insert(6);
    //    Console.WriteLine($"Count after Insertion of 6: {sampleHeap.data.Count()}");
    //    Console.WriteLine($"Last Node: {sampleHeap.data[sampleHeap.data.Count() - 1]}");
       sampleHeap.Delete();
       Console.WriteLine($"Count after Deletion: {sampleHeap.data.Count()}");
       Console.WriteLine($"First Node: {sampleHeap.data[0]}");
       Console.WriteLine($"Last Node: {sampleHeap.data[sampleHeap.data.Count() - 1]}");
    //    sampleHeap.Insert(95);
    //    Console.WriteLine($"Count after Insertion of 95: {sampleHeap.data.Count()}");
    //    Console.WriteLine($"Last Node: {sampleHeap.data[sampleHeap.data.Count() - 1]}");
    }   

    class Heap
    {
        public List<int> data;

        public Heap(List<int> data)
        {
            this.data = data;
        }

        private int _rootNode()
        {
            return data[0];
        }
        private int _lastNode()
        {
            return data[data.Count() - 1];
        }
        private int _parentIndex(int index)
        {
            return (index - 1) / 2;
        }
        private int _leftChildIndex(int index)
        {
            return (index * 2) + 1;
        }
        private int _rightChildIndex(int index)
        {
            return (index * 2) + 2;
        }

        public void Insert(int value)
        {
            data.Add(value);
            int new_node_index = data.Count() - 1;

            while (new_node_index > 0 && data[new_node_index] > data[_parentIndex(new_node_index)])
            {
                (data[new_node_index], data[_parentIndex(new_node_index)]) = (data[_parentIndex(new_node_index)], data[new_node_index]);
                new_node_index = _parentIndex(new_node_index);
            }
        }

        public void Delete()
        {
            data[0] = data[data.Count() - 1];
            data.RemoveAt(data.Count() - 1);
            int trickle_node_index = 0;

            while (_hasGreaterChild(trickle_node_index))
            {
                int larger_child_index = _greaterChildIndex(trickle_node_index);

                (data[trickle_node_index], data[larger_child_index]) = (data[larger_child_index], data[trickle_node_index]);
                trickle_node_index = larger_child_index;
            }
        }
        private bool _hasGreaterChild(int index)
        {
            return (_leftChildIndex(index) < data.Count()  && data[_leftChildIndex(index)] > data[index] ) || (_rightChildIndex(index) < data.Count()  && data[_rightChildIndex(index)] > data[index] );
        }
        private int _greaterChildIndex(int index)
        {
            if(data[_rightChildIndex(index)] <= 0)
            {
                return _leftChildIndex(index);
            }

            if(data[_rightChildIndex(index)] > data[_leftChildIndex(index)])
            {
                return _rightChildIndex(index);
            }
            else
            {
                return _leftChildIndex(index);
            }
        }
        
    }
    
}