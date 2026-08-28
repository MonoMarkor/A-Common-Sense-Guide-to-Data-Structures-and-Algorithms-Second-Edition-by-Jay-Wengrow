using System.Security.Cryptography.X509Certificates;

public class Program
{

    static void Main(string[] args)
    {

        Node node1 = new Node("once");
        Node node2 = new Node("upon");
        Node node3 = new Node("a");
        Node node4 = new Node("time");

        LinkedList list = new LinkedList(node1);
        // Console.WriteLine(list.Read(3));
        // Console.WriteLine(list.IndexOf("time"));
        
        // list.InsertAtIndex(3, "crazy");
        // Console.WriteLine(list.Read(3));
        // list.DeleteAtIndex(3);
        // Console.WriteLine(list.Read(3));

        // list.PrintAllValues();

         DoubleNode dNode1 = new DoubleNode("once");
        DoubleNode dNode2 = new DoubleNode("upon");
        DoubleNode dNode3 = new DoubleNode("a");
        DoubleNode dNode4 = new DoubleNode("time");

        node1.nextNode = node2;
        node2.nextNode = node3;
        node3.nextNode = node4;

        dNode1.nextNode = dNode2;
        dNode2.nextNode = dNode3;
        dNode3.nextNode = dNode4;

        dNode4.previousNode = dNode3;
        dNode3.previousNode = dNode2;
        dNode2.previousNode = dNode1;

        DoublyLinkedList biList = new DoublyLinkedList(dNode1, dNode4);
        // biList.PrintAllValuesReverse();

        // Console.WriteLine(list.GetLastElement());

        list.ReverseList();
        list.PrintAllValues();

      
    }

    class Node
    {
        public string data;
        public Node? nextNode;

        public Node(string data)
        {
            this.data = data;
            this.nextNode = null;
        }
    }

    class DoubleNode
    {
        public string data;
        public DoubleNode? nextNode;
        public DoubleNode? previousNode;

        public DoubleNode(string data)
        {
            this.data = data;
        }
    }

    class LinkedList
    {
        Node firstNode;

        public LinkedList(Node firstNode)
        {
            this.firstNode = firstNode;
        }

        public string Read(int index)
        {
            Node currentNode = firstNode;
            int currentIndex = 0;

            while (currentIndex < index)
            {
                currentNode = currentNode.nextNode;
                currentIndex++;

                if(currentNode == null)
                {
                    return "";
                }
            }
            return currentNode.data;
        }

        public int? IndexOf(string value)
        {
            Node currentNode = firstNode;
            int currentIndex = 0;

            do
            {
                if(currentNode.data == value)
                {
                    return currentIndex;
                }

                currentNode = currentNode.nextNode;
                currentIndex++;

            }
            while (currentNode != null);

            return null;
        }

        public void InsertAtIndex(int index, string value)
        {
            Node newNode = new Node(value);

            if (index == 0)
            {
                newNode.nextNode = firstNode;
                firstNode = newNode;
                return;
            }

            Node currentNode = firstNode;
            int currentIndex = 0;

            while (currentIndex < (index - 1))
            {
                currentNode = currentNode.nextNode;
                currentIndex++;
            }

            newNode.nextNode = currentNode.nextNode;
            currentNode.nextNode = newNode;
            return;
        }

        public void DeleteAtIndex(int index)
        {

            if (index == 0)
            {
                firstNode = firstNode.nextNode;
                return;
            }

            Node currentNode = firstNode;
            int currentIndex = 0;

            while (currentIndex < (index - 1))
            {
                currentNode = currentNode.nextNode;
                currentIndex++;
            }

            Node nodeAfterDeletedNode = currentNode.nextNode.nextNode;
            currentNode.nextNode = nodeAfterDeletedNode;
            return;
        }

        public void PrintAllValues()
        {
            Node currentNode = firstNode;

            while (currentNode != null)
            {
                Console.WriteLine(currentNode.data);
                currentNode = currentNode.nextNode;
            }
        }

        public string GetLastElement()
        {
            Node currentNode = firstNode;
            string value = currentNode.data;

            while(currentNode != null)
            {
                value = currentNode.data;
                currentNode = currentNode.nextNode;
            }

            return value;
        }

        public void ReverseList()
        {
            Node previousNode = null;
            Node currentNode = firstNode;
            Node nextNode = currentNode.nextNode;

            while (nextNode != null)
            {
                currentNode.nextNode = previousNode;
                (previousNode, currentNode, nextNode) = (currentNode, nextNode, nextNode.nextNode);
            }
            currentNode.nextNode = previousNode;
            (previousNode, currentNode) = (currentNode, nextNode);
            firstNode = previousNode;
        }

        public void DeleteNode(Node accessNode)
        {
            accessNode.data = accessNode.nextNode.data;
            accessNode.nextNode = accessNode.nextNode.nextNode;
        }

    }

    class DoublyLinkedList
    {
        public DoubleNode firstNode = null;
        DoubleNode lastNode = null;

        public DoublyLinkedList(DoubleNode firstNode = null, DoubleNode lastNode = null)
        {
            this.firstNode = firstNode;
            this.lastNode = lastNode;
        }

        public void InsertAtEnd(string value)
        {
            DoubleNode newNode = new DoubleNode(value);

            if (firstNode == null)
            {
                firstNode = newNode;
                lastNode = newNode;
            }
            else
            {
                newNode.previousNode = lastNode;
                lastNode.nextNode = newNode;
            }
        }

        public DoubleNode RemoveFromFront()
        {
            DoubleNode removedNode = firstNode;
            firstNode = firstNode.nextNode;
            return removedNode;
        }

        public void PrintAllValuesReverse()
        {
            DoubleNode currentNode = lastNode;

            while (currentNode != null)
            {
                Console.WriteLine(currentNode.data);
                currentNode = currentNode.previousNode;
            }
        }
    }

    class Queue
    {
        DoublyLinkedList queue;

        public Queue()
        {
            queue = new DoublyLinkedList();
        }

        public void enqueue(string element)
        {
            queue.InsertAtEnd(element);
        }

        public string dequeue()
        {
            DoubleNode removedNode = queue.RemoveFromFront();
            return removedNode.data;
        }

        public string read()
        {
            if (queue.firstNode != null)
            {
                return queue.firstNode.data;
            }
            return null;
        }

    }
   
}